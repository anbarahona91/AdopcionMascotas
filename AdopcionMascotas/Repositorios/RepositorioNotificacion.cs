using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Models;
using Dapper;
using Microsoft.Extensions.Logging;
using System.Data;

namespace AdopcionMascotas.Repositorios
{
	public class RepositorioNotificacion : IRepositorioNotificacion
	{
		private readonly IDbConnection _cn;
		private readonly ILogger<RepositorioNotificacion> _logger;

		public RepositorioNotificacion(IDbConnection cn, ILogger<RepositorioNotificacion> logger)
		{
			_cn = cn;
			_logger = logger;
		}

		// Dashboard
		public Task<int> ContarPendientesGlobal()
		{
			const string sql = @"SELECT COUNT(1) FROM MASCOTA.NOTIF_NOTIFICACION WHERE ESTADO = 'Pendiente'";
			return _cn.ExecuteScalarAsync<int>(sql);
		}

		public Task<int> ContarPendientesPorUsuario(int idUsuario)
		{
			const string sql = @"SELECT COUNT(1) FROM MASCOTA.NOTIF_NOTIFICACION WHERE ID_USUARIO_DEST = :Id AND ESTADO = 'Pendiente'";
			return _cn.ExecuteScalarAsync<int>(sql, new { Id = idUsuario });
		}

		public Task<int> ContarSeguimientosPorUsuario(int idUsuario)
		{
			const string sql = @"
				SELECT COUNT(1)
				FROM MASCOTA.NOTIF_NOTIFICACION
				WHERE ID_USUARIO_DEST = :Id
				  AND TIPO = 'Seguimiento'
				  AND ESTADO IN ('Pendiente','Enviada')
				  AND (FECHA_VENCIMIENTO IS NULL OR FECHA_VENCIMIENTO >= SYSDATE)";
			return _cn.ExecuteScalarAsync<int>(sql, new { Id = idUsuario });
		}

		// CRUD
		public async Task<int> Crear(Notificacion n)
		{
			const string sql = @"
				INSERT INTO MASCOTA.NOTIF_NOTIFICACION
				(ID_USUARIO_DEST, TIPO, TITULO, MENSAJE, ESTADO, PRIORIDAD, FECHA_CREACION, FECHA_ENVIO, FECHA_VENCIMIENTO, LEIDA, ORIGEN, REFERENCIA_ID, CREADO_POR)
				VALUES
				(:IdUsuarioDest, :Tipo, :Titulo, :Mensaje, :Estado, :Prioridad, SYSDATE, :FechaEnvio, :FechaVencimiento, :Leida, :Origen, :ReferenciaId, :CreadoPor)
				RETURNING ID INTO :Id";

			var p = new DynamicParameters();
			p.Add(":IdUsuarioDest", n.IdUsuarioDest);
			p.Add(":Tipo", n.Tipo.ToString());
			p.Add(":Titulo", n.Titulo);
			p.Add(":Mensaje", n.Mensaje);
			p.Add(":Estado", n.Estado.ToString());
			p.Add(":Prioridad", n.Prioridad.ToString());
			p.Add(":FechaEnvio", n.FechaEnvio);
			p.Add(":FechaVencimiento", n.FechaVencimiento);
			p.Add(":Leida", n.Leida ? "S" : "N");
			p.Add(":Origen", n.Origen);
			p.Add(":ReferenciaId", n.ReferenciaId);
			p.Add(":CreadoPor", n.CreadoPor);
			p.Add(":Id", dbType: DbType.Int32, direction: ParameterDirection.Output);

			await _cn.ExecuteAsync(sql, p);
			return p.Get<int>("Id");
		}

		public Task MarcarComoLeida(int idNotificacion)
		{
			const string sql = @"
				UPDATE MASCOTA.NOTIF_NOTIFICACION
				SET ESTADO = 'Leida', LEIDA = 'S'
				WHERE ID = :Id";
			return _cn.ExecuteAsync(sql, new { Id = idNotificacion });
		}

		public Task<IEnumerable<Notificacion>> ListarPendientesPorUsuario(int idUsuario, int top = 10)
		{
			const string sql = @"
				SELECT * FROM (
				  SELECT
					ID, ID_USUARIO_DEST AS IdUsuarioDest, TIPO, TITULO, MENSAJE, ESTADO,
					PRIORIDAD, FECHA_CREACION AS FechaCreacion, FECHA_ENVIO AS FechaEnvio,
					FECHA_VENCIMIENTO AS FechaVencimiento, LEIDA, ORIGEN, REFERENCIA_ID AS ReferenciaId, CREADO_POR AS CreadoPor,
					ROW_NUMBER() OVER (ORDER BY NVL(FECHA_VENCIMIENTO, FECHA_CREACION) ASC) AS RN
				  FROM MASCOTA.NOTIF_NOTIFICACION
				  WHERE ID_USUARIO_DEST = :Id AND ESTADO IN ('Pendiente','Enviada')
				)
				WHERE RN <= :Top";
			return _cn.QueryAsync<Notificacion>(sql, new { Id = idUsuario, Top = top });
		}

		public Task VencerExpiradas()
		{
			const string sql = @"
				UPDATE MASCOTA.NOTIF_NOTIFICACION
				SET ESTADO = 'Vencida'
				WHERE ESTADO IN ('Pendiente','Enviada')
				  AND FECHA_VENCIMIENTO IS NOT NULL
				  AND FECHA_VENCIMIENTO < SYSDATE";
			return _cn.ExecuteAsync(sql);
		}
	}
}
