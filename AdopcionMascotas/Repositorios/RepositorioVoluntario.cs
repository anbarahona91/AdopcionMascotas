using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Models;
using Dapper;
using System.Data;

namespace AdopcionMascotas.Repositorios
{
	/// <summary>
	/// Repositorio Dapper para VOLUNTARIO_SOLICITUD.
	/// </summary>
	public class RepositorioVoluntario : IRepositorioVoluntario
	{
		private readonly IDbConnection _db;
		private readonly ILogger<RepositorioVoluntario> _logger;

		public RepositorioVoluntario(IDbConnection db, ILogger<RepositorioVoluntario> logger)
		{
			_db = db;
			_logger = logger;
		}

		public async Task<int> CrearAsync(VoluntarioSolicitud e)
		{
			const string sql = @"
				INSERT INTO VOLUNTARIO_SOLICITUD
				 (ID, NOMBRE_COMPLETO, CORREO, TELEFONO, DEPARTAMENTO, MUNICIPIO,
				  DISPONIBILIDAD, AREAS_INTERES, MENSAJE, ID_REFUGIO, ESTADO,
				  FECHA_CREACION, CREADO_POR)
				VALUES
				 (SEQ_VOLUNTARIO_SOLICITUD.NEXTVAL, :NombreCompleto, :Correo, :Telefono, :Departamento, :Municipio,
				  :Disponibilidad, :AreasInteres, :Mensaje, :IdRefugio, :EstadoStr,
				  SYSDATE, :CreadoPor)
				RETURNING ID INTO :Id";

			// OJO: no enviar el enum como número si la columna es VARCHAR2
			var p = new DynamicParameters();
			p.Add("NombreCompleto", e.NombreCompleto);
			p.Add("Correo", e.Correo);
			p.Add("Telefono", e.Telefono);
			p.Add("Departamento", e.Departamento);
			p.Add("Municipio", e.Municipio);
			p.Add("Disponibilidad", e.Disponibilidad);
			p.Add("AreasInteres", e.AreasInteres);
			p.Add("Mensaje", e.Mensaje);
			p.Add("IdRefugio", e.IdRefugio);
			p.Add("EstadoStr", e.Estado.ToString()); // <--- string
			p.Add("CreadoPor", e.CreadoPor ?? "public");
			p.Add("Id", dbType: DbType.Int32, direction: ParameterDirection.Output); // <--- sin ":", importantísimo

			await _db.ExecuteAsync(sql, p);
			return p.Get<int>("Id"); // <--- sin ":", importantísimo
		}

		public async Task<(IEnumerable<VoluntarioSolicitud> items, int total)>
			BuscarPaginadoAsync(string? q, EstadoVoluntario? estado, int? idRefugio, int pagina, int tamPagina)
		{
			var filtro = new List<string> { "1=1" };
			if (!string.IsNullOrWhiteSpace(q))
				filtro.Add("(UPPER(NOMBRE_COMPLETO) LIKE UPPER(:Q) OR UPPER(CORREO) LIKE UPPER(:Q) OR TELEFONO LIKE :QTel)");
			if (estado.HasValue)
				filtro.Add("ESTADO = :Estado");                 // ESTADO es VARCHAR2 en BD
			if (idRefugio.HasValue)
				filtro.Add("ID_REFUGIO = :IdRefugio");

			string where = string.Join(" AND ", filtro);

			// UNA SOLA SENTENCIA: total con COUNT OVER, paginación con ROW_NUMBER
			string sql = $@"
				SELECT *
				FROM (
				  SELECT
					t.ID,
					t.NOMBRE_COMPLETO        AS NombreCompleto,
					t.CORREO,
					t.TELEFONO,
					t.DEPARTAMENTO,
					t.MUNICIPIO,
					t.DISPONIBILIDAD,
					t.AREAS_INTERES          AS AreasInteres,
					t.MENSAJE,
					t.ID_REFUGIO             AS IdRefugio,
					CASE t.ESTADO
					  WHEN 'Pendiente' THEN 0
					  WHEN 'Aprobado'  THEN 1
					  WHEN 'Rechazado' THEN 2
					  WHEN 'Archivado' THEN 3
					END                      AS Estado,
					t.FECHA_CREACION         AS FechaCreacion,
					t.FECHA_ACTUALIZ         AS FechaActualizacion,
					t.CREADO_POR             AS CreadoPor,
					t.ACTUALIZADO_POR        AS ActualizadoPor,
					ROW_NUMBER() OVER (ORDER BY t.FECHA_CREACION DESC) AS rn,
					COUNT(*)    OVER ()      AS total_count
				  FROM VOLUNTARIO_SOLICITUD t
				  WHERE {where}
				)
				WHERE rn BETWEEN :Desde AND :Hasta";

			var desde = ((pagina - 1) * tamPagina) + 1;
			var hasta = pagina * tamPagina;

			var rows = await _db.QueryAsync<VoluntarioSolicitudRow>(sql, new
			{
				Q = $"%{q?.Trim()}%",
				QTel = $"%{q?.Trim()}%",
				Estado = estado?.ToString(),
				IdRefugio = idRefugio,
				Desde = desde,
				Hasta = hasta
			});

			var lista = rows.Select(r => r.ToEntity()).ToList();
			var total = rows.FirstOrDefault()?.TotalCount ?? 0;

			return (lista, total);
		}

		// DTO interno para leer las columnas extra (rn, total_count)
		private sealed class VoluntarioSolicitudRow
		{
			public int Id { get; set; }
			public string NombreCompleto { get; set; } = "";
			public string Correo { get; set; } = "";
			public string? Telefono { get; set; }
			public string? Departamento { get; set; }
			public string? Municipio { get; set; }
			public string Disponibilidad { get; set; } = "Flexible";
			public string? AreasInteres { get; set; }
			public string? Mensaje { get; set; }
			public int? IdRefugio { get; set; }
			public EstadoVoluntario Estado { get; set; }
			public DateTime FechaCreacion { get; set; }
			public DateTime? FechaActualizacion { get; set; }
			public string? CreadoPor { get; set; }
			public string? ActualizadoPor { get; set; }

			// extras de la consulta
			public int Rn { get; set; }
			public int TotalCount { get; set; }

			public VoluntarioSolicitud ToEntity() => new VoluntarioSolicitud
			{
				Id = Id,
				NombreCompleto = NombreCompleto,
				Correo = Correo,
				Telefono = Telefono,
				Departamento = Departamento,
				Municipio = Municipio,
				Disponibilidad = Disponibilidad,
				AreasInteres = AreasInteres,
				Mensaje = Mensaje,
				IdRefugio = IdRefugio,
				Estado = Estado,
				FechaCreacion = FechaCreacion,
				FechaActualizacion = FechaActualizacion,
				CreadoPor = CreadoPor,
				ActualizadoPor = ActualizadoPor
			};
		}

		public Task<VoluntarioSolicitud?> ObtenerPorIdAsync(int id)
		{
			const string sql = @"
				SELECT
				 ID, NOMBRE_COMPLETO AS NombreCompleto, CORREO, TELEFONO, DEPARTAMENTO, MUNICIPIO,
				 DISPONIBILIDAD, AREAS_INTERES AS AreasInteres, MENSAJE, ID_REFUGIO AS IdRefugio,
				 CASE ESTADO
				   WHEN 'Pendiente' THEN 0
				   WHEN 'Aprobado'  THEN 1
				   WHEN 'Rechazado' THEN 2
				   WHEN 'Archivado' THEN 3
				 END AS Estado,
				 FECHA_CREACION AS FechaCreacion, FECHA_ACTUALIZ AS FechaActualizacion,
				 CREADO_POR AS CreadoPor, ACTUALIZADO_POR AS ActualizadoPor
				FROM VOLUNTARIO_SOLICITUD
				WHERE ID = :Id
				";
			return _db.QueryFirstOrDefaultAsync<VoluntarioSolicitud>(sql, new { Id = id });
		}

		public async Task<bool> ActualizarEstadoAsync(int id, EstadoVoluntario nuevoEstado, string usuario)
		{
			const string sql = @"
				UPDATE VOLUNTARIO_SOLICITUD
				SET ESTADO = :Estado, ACTUALIZADO_POR = :Usuario, FECHA_ACTUALIZ = SYSDATE
				WHERE ID = :Id
				";
			var filas = await _db.ExecuteAsync(sql, new { Id = id, Estado = nuevoEstado.ToString(), Usuario = usuario });
			return filas > 0;
		}

		public async Task<bool> AsignarRefugioAsync(int id, int? idRefugio, string usuario)
		{
			const string sql = @"
				UPDATE VOLUNTARIO_SOLICITUD
				SET ID_REFUGIO = :IdRefugio, ACTUALIZADO_POR = :Usuario, FECHA_ACTUALIZ = SYSDATE
				WHERE ID = :Id
				";
			var filas = await _db.ExecuteAsync(sql, new { Id = id, IdRefugio = idRefugio, Usuario = usuario });
			return filas > 0;
		}

		public Task<bool> ArchivarAsync(int id, string usuario) =>
			ActualizarEstadoAsync(id, EstadoVoluntario.Archivado, usuario);
	}
}
