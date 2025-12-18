using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Models;
using Dapper;
using Microsoft.Extensions.Logging;
using System.Data;

namespace AdopcionMascotas.Repositorios
{
	public class RepositorioAdopcion : IRepositorioAdopcion
	{
		private readonly IDbConnection _cn;
		private readonly ILogger<RepositorioAdopcion> _logger;

		public RepositorioAdopcion(IDbConnection cn, ILogger<RepositorioAdopcion> logger)
		{
			_cn = cn;
			_logger = logger;
		}

		// ------- Dashboard
		public async Task<int> ContarFinalizadas()
		{
			const string sql = @"SELECT COUNT(1) FROM MASCOTA.ADOPCION_SOLICITUD WHERE ESTADO = 'Finalizada'";
			return await _cn.ExecuteScalarAsync<int>(sql);
		}

		public async Task<int> ContarPendientesPorRefugio(int idRefugio)
		{
			const string sql = @"SELECT COUNT(1) FROM MASCOTA.ADOPCION_SOLICITUD WHERE ID_REFUGIO = :id AND ESTADO = 'Pendiente'";
			return await _cn.ExecuteScalarAsync<int>(sql, new { id = idRefugio });
		}

		public async Task<int> ContarFinalizadasPorRefugio(int idRefugio)
		{
			const string sql = @"SELECT COUNT(1) FROM MASCOTA.ADOPCION_SOLICITUD WHERE ID_REFUGIO = :id AND ESTADO = 'Finalizada'";
			return await _cn.ExecuteScalarAsync<int>(sql, new { id = idRefugio });
		}

		// ------- Solicitudes
		public async Task<int> CrearSolicitud(SolicitudAdopcion s)
		{
			//Evitar duplicados (una solicitud pendiente por adoptante/mascota)
			const string existeSql = @"
					SELECT COUNT(1) 
					FROM MASCOTA.ADOPCION_SOLICITUD
					WHERE ID_MASCOTA = :IdMascota
					  AND ID_ADOPTANTE = :IdAdoptante
					  AND ESTADO IN ('Pendiente','Aprobada')";
			var existe = await _cn.ExecuteScalarAsync<int>(existeSql, new { s.IdMascota, s.IdAdoptante });
			if (existe > 0) throw new InvalidOperationException("Ya existe una solicitud activa para esta mascota.");

			const string sql = @"
				INSERT INTO MASCOTA.ADOPCION_SOLICITUD
				(ID_MASCOTA, ID_ADOPTANTE, ID_REFUGIO, ESTADO, MENSAJE, FECHA_CREACION, CREADO_POR, ACTIVO)
				VALUES
				(:IdMascota, :IdAdoptante, :IdRefugio, :Estado, :Mensaje, SYSDATE, :CreadoPor, 'S')
				RETURNING ID INTO :Id";

			var p = new DynamicParameters();
			p.Add(":IdMascota", s.IdMascota);
			p.Add(":IdAdoptante", s.IdAdoptante);
			p.Add(":IdRefugio", s.IdRefugio);
			p.Add(":Estado", s.Estado.ToString());
			p.Add(":Mensaje", s.Mensaje);
			p.Add(":CreadoPor", s.CreadoPor);
			p.Add(":Id", dbType: DbType.Int32, direction: ParameterDirection.Output);

			await _cn.ExecuteAsync(sql, p);
			return p.Get<int>("Id");
		}

		public async Task<SolicitudAdopcion?> ObtenerSolicitud(int id)
		{
			const string sql = @"
					SELECT 
						ID,
						ID_MASCOTA      AS IdMascota,
						ID_ADOPTANTE    AS IdAdoptante,
						ID_REFUGIO      AS IdRefugio,
						ESTADO,
						MENSAJE,
						FECHA_CREACION      AS FechaCreacion,
						CREADO_POR          AS CreadoPor,
						FECHA_ACTUALIZACION AS FechaActualizacion,
						ACTUALIZADO_POR     AS ActualizadoPor,
						CASE WHEN ACTIVO='S' THEN 1 ELSE 0 END AS Activo
					FROM MASCOTA.ADOPCION_SOLICITUD
					WHERE ID = :Id";
			var dto = await _cn.QueryFirstOrDefaultAsync<SolicitudAdopcion>(sql, new { Id = id });
			return dto;
		}

		public async Task ActualizarEstadoSolicitud(int idSolicitud, EstadoSolicitud nuevoEstado, string usuarioAct)
		{
			const string sql = @"
				UPDATE MASCOTA.ADOPCION_SOLICITUD
				SET ESTADO = :Estado, FECHA_ACTUALIZACION = SYSDATE, ACTUALIZADO_POR = :Usuario
				WHERE ID = :Id";

			await _cn.ExecuteAsync(sql, new { Estado = nuevoEstado.ToString(), Usuario = usuarioAct, Id = idSolicitud });
		}

		public async Task<bool> ActualizarEstadoSolicitudSi(int idSolicitud, EstadoSolicitud estadoActualEsperado, EstadoSolicitud nuevoEstado, string usuarioAct)
		{
			const string sql = @"
				UPDATE MASCOTA.ADOPCION_SOLICITUD
				   SET ESTADO = :Nuevo, FECHA_ACTUALIZACION = SYSDATE, ACTUALIZADO_POR = :Usr
				 WHERE ID = :Id
				   AND ESTADO = :Actual";
			var filas = await _cn.ExecuteAsync(sql, new
			{
				Nuevo = nuevoEstado.ToString(),
				Usr = usuarioAct,
				Id = idSolicitud,
				Actual = estadoActualEsperado.ToString()
			});
			return filas == 1;
		}

		public async Task<IEnumerable<SolicitudAdopcion>> ListarSolicitudesPorAdoptante(int idAdoptante, EstadoSolicitud? estado = null)
		{
			const string sql = @"
				SELECT ID, ID_MASCOTA AS IdMascota, ID_ADOPTANTE AS IdAdoptante, ID_REFUGIO AS IdRefugio,
					   ESTADO, MENSAJE, FECHA_CREACION AS FechaCreacion, CREADO_POR AS CreadoPor,
					   FECHA_ACTUALIZACION AS FechaActualizacion, ACTUALIZADO_POR AS ActualizadoPor,
					   CASE WHEN ACTIVO='S' THEN 1 ELSE 0 END AS Activo
				FROM MASCOTA.ADOPCION_SOLICITUD
				WHERE ID_ADOPTANTE = :Id AND (:Estado IS NULL OR ESTADO = :Estado)
				ORDER BY FECHA_CREACION DESC";

			return await _cn.QueryAsync<SolicitudAdopcion>(sql, new { Id = idAdoptante, Estado = estado?.ToString() });
		}

		public async Task<IEnumerable<SolicitudAdopcion>> ListarSolicitudesPorAdoptanteConNombres(
			int idAdoptante, EstadoSolicitud? estado = null)
		{
			const string sql = @"
				SELECT
					s.ID,
					s.ID_MASCOTA        AS IdMascota,
					m.NOMBRE            AS MascotaNombre,
					s.ID_ADOPTANTE      AS IdAdoptante,
					s.ID_REFUGIO        AS IdRefugio,
					r.NOMBRE            AS RefugioNombre,
					s.ESTADO,
					s.MENSAJE,
					s.FECHA_CREACION    AS FechaCreacion,
					s.CREADO_POR        AS CreadoPor,
					s.FECHA_ACTUALIZACION AS FechaActualizacion,
					s.ACTUALIZADO_POR     AS ActualizadoPor,
					CASE WHEN s.ACTIVO='S' THEN 1 ELSE 0 END AS Activo
				FROM MASCOTA.ADOPCION_SOLICITUD s
				JOIN MASCOTA.MASCOTA  m ON m.ID_MASCOTA   = s.ID_MASCOTA
				JOIN MASCOTA.REFUGIO  r ON r.ID_REFUGIO   = s.ID_REFUGIO
				WHERE s.ID_ADOPTANTE = :Id
				  AND (:Estado IS NULL OR s.ESTADO = :Estado)
				ORDER BY s.FECHA_CREACION DESC";

			return await _cn.QueryAsync<SolicitudAdopcion>(sql, new
			{
				Id = idAdoptante,
				Estado = estado?.ToString()
			});
		}


		public async Task<IEnumerable<SolicitudAdopcion>> ListarSolicitudesPorRefugio(int idRefugio, EstadoSolicitud? estado = null, int pagina = 1, int tam = 20)
		{
			const string sql = @"
				SELECT * FROM (
				  SELECT
					ID, ID_MASCOTA AS IdMascota, ID_ADOPTANTE AS IdAdoptante, ID_REFUGIO AS IdRefugio,
					ESTADO, MENSAJE, FECHA_CREACION AS FechaCreacion, CREADO_POR AS CreadoPor,
					FECHA_ACTUALIZACION AS FechaActualizacion, ACTUALIZADO_POR AS ActualizadoPor,
					CASE WHEN ACTIVO='S' THEN 1 ELSE 0 END AS Activo,
					ROW_NUMBER() OVER (ORDER BY FECHA_CREACION DESC) AS RN
				  FROM MASCOTA.ADOPCION_SOLICITUD
				  WHERE ID_REFUGIO = :Id AND (:Estado IS NULL OR ESTADO = :Estado)
				)
				WHERE RN BETWEEN (:Offset + 1) AND (:Offset + :Tam)";

			var p = new
			{
				Id = idRefugio,
				Estado = estado?.ToString(),
				Offset = (pagina - 1) * tam,
				Tam = tam
			};
			return await _cn.QueryAsync<SolicitudAdopcion>(sql, p);
		}

		public async Task<IEnumerable<SolicitudAdopcion>> ListarSolicitudesPorRefugioConNombres(
			int idRefugio, EstadoSolicitud? estado = null, int pagina = 1, int tam = 20)
		{
			const string sql = @"
				SELECT * FROM (
				  SELECT
					s.ID,
					s.ID_MASCOTA           AS IdMascota,
					m.NOMBRE               AS MascotaNombre,
					s.ID_ADOPTANTE         AS IdAdoptante,
					(NVL(TRIM(u.NOMBRE), '')) AS AdoptanteNombre,
					s.ID_REFUGIO           AS IdRefugio,
					r.NOMBRE               AS RefugioNombre,
					s.ESTADO,
					s.MENSAJE,
					s.FECHA_CREACION       AS FechaCreacion,
					s.CREADO_POR           AS CreadoPor,
					s.FECHA_ACTUALIZACION  AS FechaActualizacion,
					s.ACTUALIZADO_POR      AS ActualizadoPor,
					CASE WHEN s.ACTIVO='S' THEN 1 ELSE 0 END AS Activo,
					ROW_NUMBER() OVER (ORDER BY s.FECHA_CREACION DESC) AS RN
				  FROM MASCOTA.ADOPCION_SOLICITUD s
				  JOIN MASCOTA.MASCOTA  m ON m.ID_MASCOTA  = s.ID_MASCOTA
				  JOIN MASCOTA.REFUGIO  r ON r.ID_REFUGIO  = s.ID_REFUGIO
				  LEFT JOIN MASCOTA.USUARIO u ON u.ID    = s.ID_ADOPTANTE   -- ajusta esquema/campos si difiere
				  WHERE s.ID_REFUGIO = :Id AND (:Estado IS NULL OR s.ESTADO = :Estado)
				)
				WHERE RN BETWEEN (:Offset + 1) AND (:Offset + :Tam)";

			var p = new
			{
				Id = idRefugio,
				Estado = estado?.ToString(),
				Offset = (pagina - 1) * tam,
				Tam = tam
			};

			return await _cn.QueryAsync<SolicitudAdopcion>(sql, p);
		}


		// ------- Registro de adopción
		public async Task<int> RegistrarAdopcion(RegistroAdopcion r)
		{
			// Asegurar conexión abierta ANTES de BeginTransaction
			if (_cn.State != ConnectionState.Open)
				_cn.Open(); // o: await (_cn as DbConnection)!.OpenAsync();

			using var tx = _cn.BeginTransaction();

			try
			{
				var sol = await ObtenerSolicitud(r.IdSolicitud);
				if (sol is null) throw new InvalidOperationException("Solicitud no encontrada.");
				if (sol.Estado != EstadoSolicitud.Aprobada)
					throw new InvalidOperationException("Solo se puede finalizar una solicitud aprobada.");

				const string ins = @"
					INSERT INTO MASCOTA.ADOPCION_REGISTRO (ID_SOLICITUD, FECHA_ADOPCION, OBSERVACION, CREADO_POR)
					VALUES (:IdSolicitud, :FechaAdopcion, :Observacion, :CreadoPor)
					RETURNING ID INTO :Id";

				var p = new DynamicParameters();
				p.Add(":IdSolicitud", r.IdSolicitud);
				p.Add(":FechaAdopcion", r.FechaAdopcion);
				p.Add(":Observacion", r.Observacion);
				p.Add(":CreadoPor", r.CreadoPor);
				p.Add(":Id", dbType: DbType.Int32, direction: ParameterDirection.Output);

				await _cn.ExecuteAsync(ins, p, tx);

				// 1) Finaliza la solicitud
				const string upSol = @"
					UPDATE MASCOTA.ADOPCION_SOLICITUD
					   SET ESTADO = 'Finalizada',
						   FECHA_ACTUALIZACION = SYSDATE,
						   ACTUALIZADO_POR = :Usr
					 WHERE ID = :IdSolicitud";
				await _cn.ExecuteAsync(upSol, new { Usr = r.CreadoPor, IdSolicitud = r.IdSolicitud }, tx);

				// 2) Marca la mascota como ADOPTADA
				const string upMasc = @"
					UPDATE MASCOTA.MASCOTA
					   SET ESTADO_ADOPCION   = 'ADOPTADO',
						   FECHA_ACTUALIZACION = SYSTIMESTAMP
					 WHERE ID_MASCOTA = (SELECT ID_MASCOTA 
										   FROM MASCOTA.ADOPCION_SOLICITUD 
										  WHERE ID = :IdSolicitud)";
				await _cn.ExecuteAsync(upMasc, new { IdSolicitud = r.IdSolicitud }, tx);

				// 3) (Opcional) Cancelar otras solicitudes activas de la misma mascota
				const string cancelOtras = @"
					UPDATE MASCOTA.ADOPCION_SOLICITUD
					   SET ESTADO = 'Cancelada',
						   FECHA_ACTUALIZACION = SYSDATE,
						   ACTUALIZADO_POR = :Usr
					 WHERE ID_MASCOTA = (SELECT ID_MASCOTA FROM MASCOTA.ADOPCION_SOLICITUD WHERE ID = :IdSolicitud)
					   AND ID <> :IdSolicitud
					   AND ESTADO IN ('Pendiente','Aprobada')";
				await _cn.ExecuteAsync(cancelOtras, new { Usr = r.CreadoPor, IdSolicitud = r.IdSolicitud }, tx);

				tx.Commit();
				return p.Get<int>("Id");
			}
			catch (Exception ex)
			{
				tx.Rollback();
				_logger.LogError(ex, "Error al registrar adopción");
				throw;
			}
		}

		// ------- Seguimientos
		public async Task<int> CrearSeguimiento(SeguimientoAdopcion seg)
		{
			const string sql = @"
				INSERT INTO MASCOTA.ADOPCION_SEGUIMIENTO
				(ID_SOLICITUD, TIPO, FECHA_PROGRAMADA, ESTADO, NOTAS, CREADO_POR, FECHA_CREACION)
				VALUES
				(:IdSolicitud, :Tipo, :FechaProgramada, :Estado, :Notas, :CreadoPor, SYSDATE)
				RETURNING ID INTO :Id";

			var p = new DynamicParameters();
			p.Add(":IdSolicitud", seg.IdSolicitud);
			p.Add(":Tipo", seg.Tipo.ToString());
			p.Add(":FechaProgramada", seg.FechaProgramada);
			p.Add(":Estado", seg.Estado.ToString());
			p.Add(":Notas", seg.Notas);
			p.Add(":CreadoPor", seg.CreadoPor);
			p.Add(":Id", dbType: DbType.Int32, direction: ParameterDirection.Output);

			await _cn.ExecuteAsync(sql, p);
			return p.Get<int>("Id");
		}

		public Task<IEnumerable<SeguimientoAdopcion>> ListarSeguimientosPorSolicitud(int idSolicitud)
		{
			const string sql = @"
				SELECT ID, ID_SOLICITUD AS IdSolicitud, TIPO, FECHA_PROGRAMADA AS FechaProgramada,
					   ESTADO, NOTAS, CREADO_POR AS CreadoPor, FECHA_CREACION AS FechaCreacion,
					   ACTUALIZADO_POR AS ActualizadoPor, FECHA_ACTUALIZACION AS FechaActualizacion
				FROM MASCOTA.ADOPCION_SEGUIMIENTO
				WHERE ID_SOLICITUD = :Id
				ORDER BY FECHA_PROGRAMADA DESC";
			return _cn.QueryAsync<SeguimientoAdopcion>(sql, new { Id = idSolicitud });
		}

		public async Task<int> ContarSeguimientosPendientesPorUsuario(int idUsuario)
		{
			// Cuenta seguimientos de solicitudes donde el usuario es adoptante
			const string sql = @"
				SELECT COUNT(1)
				FROM MASCOTA.ADOPCION_SEGUIMIENTO SEG
				JOIN MASCOTA.ADOPCION_SOLICITUD SOL ON SOL.ID = SEG.ID_SOLICITUD
				WHERE SOL.ID_ADOPTANTE = :IdUsuario
				  AND SEG.ESTADO = 'Pendiente'
				  AND SEG.FECHA_PROGRAMADA >= TRUNC(SYSDATE) - 30"; 


			return await _cn.ExecuteScalarAsync<int>(sql, new { IdUsuario = idUsuario });
		}

		public Task ActualizarEstadoSeguimiento(int idSeguimiento, EstadoSeguimiento nuevoEstado, string usuarioAct)
		{
			const string sql = @"
				UPDATE MASCOTA.ADOPCION_SEGUIMIENTO
				SET ESTADO = :Estado, ACTUALIZADO_POR = :Usr, FECHA_ACTUALIZACION = SYSDATE
				WHERE ID = :Id";
			return _cn.ExecuteAsync(sql, new { Estado = nuevoEstado.ToString(), Usr = usuarioAct, Id = idSeguimiento });
		}

		//-------- Helpers
		public Task CambiarEstadoMascotaPorSolicitud(int idSolicitud, string nuevoEstadoAdopcion)
		{
			const string sql = @"
				UPDATE MASCOTA.MASCOTA
				   SET ESTADO_ADOPCION = :Estado,
					   FECHA_ACTUALIZACION = SYSTIMESTAMP
				 WHERE ID_MASCOTA = (SELECT ID_MASCOTA FROM MASCOTA.ADOPCION_SOLICITUD WHERE ID = :IdSolicitud)";
			return _cn.ExecuteAsync(sql, new { Estado = nuevoEstadoAdopcion, IdSolicitud = idSolicitud });
		}

	}
}
