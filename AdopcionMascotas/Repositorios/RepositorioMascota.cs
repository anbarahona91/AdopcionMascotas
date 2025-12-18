using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Models.ViewModels;
using Dapper;
using System.Data;

namespace AdopcionMascotas.Repositorios
{
	/// <summary>
	/// Repositorio para gestión de mascotas (lecturas públicas y CRUD de backoffice).
	/// </summary>
	/// <remarks>
	/// Las consultas públicas se apoyan en la vista <c>VW_MASCOTA</c>, la cual
	/// debe exponer únicamente mascotas visibles/no eliminadas. Las operaciones de
	/// backoffice escriben en la tabla <c>MASCOTA</c> (con auditoría y soft delete).
	/// </remarks>
	public class RepositorioMascota : IRepositorioMascota
	{
		private readonly IDbConnection _db;
		private readonly ILogger<RepositorioMascota> _logger;

		/// <summary>
		/// Crea una nueva instancia del repositorio de mascotas.
		/// </summary>
		/// <param name="db">Conexión a base de datos (Oracle).</param>
		/// <param name="logger">Logger para trazabilidad y diagnóstico.</param>
		/// <exception cref="ArgumentNullException">Si <paramref name="db"/> o <paramref name="logger"/> es nulo.</exception>
		public RepositorioMascota(IDbConnection db, ILogger<RepositorioMascota> logger)
		{
			_db = db ?? throw new ArgumentNullException(nameof(db));
			_logger = logger ?? throw new ArgumentNullException(nameof(logger));
		}

		/// <summary>
		/// Obtiene mascotas destacadas para la portada pública.
		/// </summary>
		/// <param name="top">Máximo de registros a devolver (por defecto 4).</param>
		/// <returns>Lista de <see cref="MascotaDestacadaDto"/>; si no hay resultados, lista vacía.</returns>
		public async Task<List<MascotaDestacadaDto>> ObtenerDestacadasAsync(int top = 4)
		{
			const string sql = @"
						SELECT *
						FROM (
							SELECT
								m.ID_MASCOTA           AS Id,
								m.NOMBRE               AS Nombre,
								m.ESPECIE              AS Especie,
								CASE
									WHEN m.EDAD_MESES < 12 THEN TO_CHAR(m.EDAD_MESES) || ' meses'
									ELSE TO_CHAR(TRUNC(m.EDAD_MESES/12)) || ' años'
								END                    AS EdadTexto,
								m.TEMPERAMENTO         AS Temperamento,
								NVL(m.FOTO_URL, '/img/Ilustraciones/imagenDefault.png') AS FotoUrl
							FROM VW_MASCOTA m
							WHERE m.DESTACADO = 'S'
							AND m.ESTADO = 1
							ORDER BY m.FECHA_INGRESO DESC
						) 
						WHERE ROWNUM <= :Top";

			var list = await _db.QueryAsync<MascotaDestacadaDto>(sql, new { Top = top });
			return list?.ToList() ?? new List<MascotaDestacadaDto>();
		}

		/// <summary>
		/// Obtiene el listado público general de mascotas disponibles para adopción.
		/// </summary>
		/// <param name="top">Máximo de registros a devolver (por defecto 30).</param>
		/// <returns>Lista de <see cref="MascotaDestacadaDto"/>; si no hay resultados, lista vacía.</returns>
		public async Task<List<MascotaDestacadaDto>> ObtenerListadoAdopcionAsync(int top = 30)
		{
			const string sql = @"
						SELECT *
						FROM (
							SELECT
								m.ID_MASCOTA           AS Id,
								m.NOMBRE               AS Nombre,
								m.ESPECIE              AS Especie,
								CASE
									WHEN m.EDAD_MESES < 12 THEN TO_CHAR(m.EDAD_MESES) || ' meses'
									ELSE TO_CHAR(TRUNC(m.EDAD_MESES/12)) || ' años'
								END                    AS EdadTexto,
								m.TEMPERAMENTO         AS Temperamento,
								NVL(m.FOTO_URL, '/img/Ilustraciones/imagenDefault.png') AS FotoUrl
							FROM VW_MASCOTA m
							WHERE m.ESTADO = 1
							ORDER BY m.DESTACADO DESC, m.FECHA_INGRESO DESC
						)
						WHERE ROWNUM <= :Top";

			var list = await _db.QueryAsync<MascotaDestacadaDto>(sql, new { Top = top });
			return list?.ToList() ?? new List<MascotaDestacadaDto>();
		}

		public async Task<MascotaDetalleViewModel?> ObtenerDetallePublicoAsync(int id)
		{
			const string sql = @"
					SELECT
						m.ID_MASCOTA                                        AS Id,
						m.NOMBRE                                            AS Nombre,
						m.ESPECIE                                           AS Especie,
						m.RAZA                                              AS Raza,
						m.SEXO                                              AS Sexo,
						m.TAMANO                                            AS Tamano,
						m.COLOR                                             AS Color,
						m.PESO_KG                                           AS PesoKg,
						m.EDAD_MESES                                        AS EdadMeses,
						CASE
							WHEN m.EDAD_MESES < 12 THEN TO_CHAR(m.EDAD_MESES) || ' meses'
							ELSE TO_CHAR(TRUNC(m.EDAD_MESES/12)) || ' años'
						END                                                 AS EdadTexto,
						m.FECHA_INGRESO                                     AS FechaIngreso,
						CASE WHEN m.ESTERILIZADO = 'S' THEN 1 ELSE 0 END    AS Esterilizado,
						CASE WHEN m.VACUNADO = 'S' THEN 1 ELSE 0 END        AS Vacunado,
						CASE WHEN m.DESPARASITADO = 'S' THEN 1 ELSE 0 END   AS Desparasitado,
						m.MICROCHIP                                         AS Microchip,
						m.ESTADO_ADOPCION                                   AS EstadoAdopcion,
						m.TEMPERAMENTO                                      AS Temperamento,
						m.DESCRIPCION                                       AS Descripcion,
						NVL(m.FOTO_URL, '/img/Ilustraciones/imagenDefault.png') AS FotoUrl,
						m.UBICACION                                         AS Ubicacion,
					    m.ID_REFUGIO   AS IdRefugio,
					    m.REFUGIO_ALIAS  AS RefugioAlias,
					    m.REFUGIO_NOMBRE AS RefugioNombre,
					    m.REFUGIO_LOGO   AS RefugioLogo
					FROM VW_MASCOTA m
					WHERE m.ID_MASCOTA = :Id
					  AND m.ESTADO = 1";

			var vm = await _db.QueryFirstOrDefaultAsync<MascotaDetalleViewModel>(sql, new { Id = id });
			return vm;
		}

		// =======================================================
		// CRUD (Backoffice)
		// =======================================================

		/// <summary>
		/// Crea una mascota en la tabla <c>MASCOTA</c>.
		/// </summary>
		/// <param name="modelo">Objeto con los campos mapeables a columnas.</param>
		/// <param name="usuario">Usuario responsable de la creación (auditoría).</param>
		/// <returns>Id generado (<c>ID_MASCOTA</c>).</returns>
		public async Task<int> CrearAsync(object modelo, string usuario)
		{
			const string sql = @"
						INSERT INTO MASCOTA (
						  NOMBRE, ESPECIE, RAZA, SEXO, TAMANO, COLOR, PESO_KG,
						  EDAD_MESES, FECHA_INGRESO,
						  ESTERILIZADO, VACUNADO, DESPARASITADO, MICROCHIP,
						  ESTADO_ADOPCION, TEMPERAMENTO, DESCRIPCION, FOTO_URL, DESTACADO, UBICACION,
						  CREADO_POR, ESTADO
						) VALUES (
						  :Nombre, :Especie, :Raza, :Sexo, :Tamano, :Color, :PesoKg,
						  :EdadMeses, :FechaIngreso,
						  :Esterilizado, :Vacunado, :Desparasitado, :Microchip,
						  :EstadoAdopcion, :Temperamento, :Descripcion, :FotoUrl, :Destacado, :Ubicacion,
						  :CreadoPor, 1
						)
						RETURNING ID_MASCOTA INTO :Id";

			var p = new DynamicParameters(modelo);
			p.Add("CreadoPor", usuario);
			p.Add("Id", dbType: DbType.Int32, direction: ParameterDirection.Output);

			await _db.ExecuteAsync(sql, p);
			return p.Get<int>("Id");
		}

		/// <summary>
		/// Actualiza una mascota por Id aplicando control de concurrencia optimista.
		/// </summary>
		/// <param name="id">Identificador de la mascota.</param>
		/// <param name="modelo">Objeto con los nuevos valores.</param>
		/// <param name="usuario">Usuario que actualiza (auditoría).</param>
		/// <param name="rowVersion">Versión esperada de fila (<c>VERSION_FILA</c>).</param>
		/// <returns>Número de filas afectadas (0 si la versión no coincide).</returns>
		public async Task<int> ActualizarAsync(int id, object modelo, string usuario, long rowVersion)
		{
			const string sql = @"
						UPDATE MASCOTA SET
						  NOMBRE = :Nombre,
						  ESPECIE = :Especie,
						  RAZA = :Raza,
						  SEXO = :Sexo,
						  TAMANO = :Tamano,
						  COLOR = :Color,
						  PESO_KG = :PesoKg,
						  EDAD_MESES = :EdadMeses,
						  FECHA_INGRESO = :FechaIngreso,
						  ESTERILIZADO = :Esterilizado,
						  VACUNADO = :Vacunado,
						  DESPARASITADO = :Desparasitado,
						  MICROCHIP = :Microchip,
						  ESTADO_ADOPCION = :EstadoAdopcion,
						  TEMPERAMENTO = :Temperamento,
						  DESCRIPCION = :Descripcion,
						  FOTO_URL = :FotoUrl,
						  DESTACADO = :Destacado,
						  UBICACION = :Ubicacion,
						  ACTUALIZADO_POR = :ActualizadoPor
						WHERE ID_MASCOTA = :Id
						  AND ESTADO = 1
						  AND VERSION_FILA = :VersionFila";

			var p = new DynamicParameters(modelo);
			p.Add("Id", id);
			p.Add("ActualizadoPor", usuario);
			p.Add("VersionFila", rowVersion);

			return await _db.ExecuteAsync(sql, p);
		}

		/// <summary>
		/// Marca una mascota como eliminada lógicamente (soft delete).
		/// </summary>
		/// <param name="id">Identificador de la mascota.</param>
		/// <param name="usuario">Usuario que realiza la eliminación.</param>
		/// <returns>Número de filas afectadas (0 si ya estaba eliminada).</returns>
		public async Task<int> EliminarLogicoAsync(int id, string usuario)
		{
			const string sql = @"
				UPDATE MASCOTA
				   SET FECHA_ELIMINACION = SYSTIMESTAMP,
					   ELIMINADO_POR     = :Usuario,
					   ESTADO            = 0
				 WHERE ID_MASCOTA = :Id
				   AND ESTADO = 1
				   AND FECHA_ELIMINACION IS NULL";
			return await _db.ExecuteAsync(sql, new { Id = id, Usuario = usuario });
		}


		/// <summary>
		/// Obtiene una mascota por Id (solo registros no eliminados).
		/// </summary>
		/// <param name="id">Identificador de la mascota.</param>
		/// <returns>
		/// Objeto dinámico con los campos principales y metadatos de auditoría; 
		/// <c>null</c> si no existe o está eliminada.
		/// </returns>
		public async Task<dynamic?> ObtenerPorIdAsync(int id)
		{
			const string sql = @"
					SELECT
					  m.ID_MASCOTA          AS ""IdMascota"",
					  m.NOMBRE              AS ""Nombre"",
					  m.ESPECIE             AS ""Especie"",
					  m.RAZA                AS ""Raza"",
					  m.SEXO                AS ""Sexo"",
					  m.TAMANO              AS ""Tamano"",
					  m.COLOR               AS ""Color"",
					  m.PESO_KG             AS ""PesoKg"",
					  m.EDAD_MESES          AS ""EdadMeses"",
					  m.FECHA_INGRESO       AS ""FechaIngreso"",
					  m.ESTERILIZADO        AS ""Esterilizado"",
					  m.VACUNADO            AS ""Vacunado"",
					  m.DESPARASITADO       AS ""Desparasitado"",
					  m.MICROCHIP           AS ""Microchip"",
					  m.ESTADO_ADOPCION     AS ""EstadoAdopcion"",
					  m.TEMPERAMENTO        AS ""Temperamento"",
					  m.DESCRIPCION         AS ""Descripcion"",
					  m.FOTO_URL            AS ""FotoUrl"",
					  m.DESTACADO           AS ""Destacado"",
					  m.UBICACION           AS ""Ubicacion"",
					  m.VERSION_FILA        AS ""VersionFila"",
					  m.FECHA_CREACION      AS ""FechaCreacion"",
					  m.CREADO_POR          AS ""CreadoPor"",
					  m.FECHA_ACTUALIZACION AS ""FechaActualizacion"",
					  m.ACTUALIZADO_POR     AS ""ActualizadoPor""
					FROM MASCOTA m
					WHERE m.ID_MASCOTA = :Id
					  AND m.ESTADO = 1
					  AND m.FECHA_ELIMINACION IS NULL";

			return await _db.QueryFirstOrDefaultAsync<dynamic>(sql, new { Id = id });
		}

		/// <summary>
		/// Devuelve el total de mascotas activas en el sistema (no adoptadas ni inactivas).
		/// </summary>
		public async Task<int> ContarActivas()
		{
			const string sql = @"
				SELECT COUNT(1)
				  FROM MASCOTA
				 WHERE ESTADO = 1
				   AND FECHA_ELIMINACION IS NULL";
			return await _db.ExecuteScalarAsync<int>(sql);
		}


		/// <summary>
		/// Devuelve la cantidad de mascotas disponibles pertenecientes a un refugio.
		/// </summary>
		public async Task<int> ContarDisponiblesPorRefugio(int idRefugio)
		{
			const string sql = @"SELECT COUNT(1)
                                 FROM MASCOTA.MASCOTA
                                 WHERE ID_REFUGIO = :IdRefugio
                                   AND ESTADO = 1";
			return await _db.ExecuteScalarAsync<int>(sql, new { IdRefugio = idRefugio });
		}

		/// <summary>
		/// Metodo de busqueda paginado
		/// </summary>
		/// <param name="q"></param>
		/// <param name="especie"></param>
		/// <param name="estadoAdopcion"></param>
		/// <param name="tamano"></param>
		/// <param name="pagina"></param>
		/// <param name="tamanoPagina"></param>
		/// <returns></returns>
		public async Task<(IEnumerable<dynamic> Items, int Total)> BuscarPaginadoAsync(
					string? q, string? especie, string? estadoAdopcion, string? tamano, int pagina, int tamanoPagina)
		{
			pagina = Math.Max(1, pagina);
			tamanoPagina = Math.Clamp(tamanoPagina, 5, 60);

			var filtros = new List<string> { "m.FECHA_ELIMINACION IS NULL AND m.ESTADO = 1" };
			var p = new DynamicParameters();

			if (!string.IsNullOrWhiteSpace(q))
			{
				filtros.Add("m.TEXTO_BUSQUEDA LIKE :Q");
				p.Add("Q", $"%{q.Trim().ToUpper()}%");
			}
			if (!string.IsNullOrWhiteSpace(especie))
			{
				filtros.Add("m.ESPECIE = :Especie");
				p.Add("Especie", especie.Trim().ToUpper());
			}
			if (!string.IsNullOrWhiteSpace(estadoAdopcion))
			{
				filtros.Add("m.ESTADO_ADOPCION = :Estado");
				p.Add("Estado", estadoAdopcion.Trim().ToUpper());
			}
			if (!string.IsNullOrWhiteSpace(tamano))
			{
				filtros.Add("m.TAMANO = :Tamano");
				p.Add("Tamano", tamano.Trim().ToUpper());
			}
			

			var where = filtros.Count > 0 ? $"WHERE {string.Join(" AND ", filtros)}" : "";

			var sqlCount = $"SELECT COUNT(1) FROM MASCOTA m {where}";
			var total = await _db.ExecuteScalarAsync<int>(sqlCount, p);

			var sql = $@"
				SELECT
				  m.ID_MASCOTA      AS ""IdMascota"",
				  m.NOMBRE          AS ""Nombre"",
				  m.ESPECIE         AS ""Especie"",
				  m.RAZA            AS ""Raza"",
				  m.SEXO            AS ""Sexo"",
				  m.TAMANO          AS ""Tamano"",
				  m.COLOR           AS ""Color"",
				  m.PESO_KG         AS ""PesoKg"",
				  m.EDAD_MESES      AS ""EdadMeses"",
				  m.FECHA_INGRESO   AS ""FechaIngreso"",
				  m.ESTERILIZADO    AS ""Esterilizado"",
				  m.VACUNADO        AS ""Vacunado"",
				  m.DESPARASITADO   AS ""Desparasitado"",
				  m.MICROCHIP       AS ""Microchip"",
				  m.ESTADO_ADOPCION AS ""EstadoAdopcion"",
				  m.TEMPERAMENTO    AS ""Temperamento"",
				  m.DESCRIPCION     AS ""Descripcion"",
				  m.FOTO_URL        AS ""FotoUrl"",
				  m.DESTACADO       AS ""Destacado"",
				  m.UBICACION       AS ""Ubicacion"",
				  m.VERSION_FILA    AS ""VersionFila""
				FROM MASCOTA m
				{where}
				ORDER BY m.DESTACADO DESC, m.FECHA_INGRESO DESC, m.ID_MASCOTA DESC
				OFFSET :Skip ROWS FETCH NEXT :Take ROWS ONLY";

			p.Add("Skip", (pagina - 1) * tamanoPagina);
			p.Add("Take", tamanoPagina);

			var items = await _db.QueryAsync(sql, p);
			return (items, total);
		}

	}
}
