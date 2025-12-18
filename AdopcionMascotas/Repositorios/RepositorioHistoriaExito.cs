using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Models;
using AdopcionMascotas.Models.ViewModels;
using Dapper;
using System.Data;

namespace AdopcionMascotas.Repositorios
{
	/// <summary>
	/// Repositorio para Historias de Éxito (Oracle + Dapper).
	/// </summary>
	public class RepositorioHistoriaExito : IRepositorioHistoriaExito
	{
		private readonly IDbConnection _db;
		private readonly ILogger<RepositorioHistoriaExito> _logger;

		public RepositorioHistoriaExito(IDbConnection db, ILogger<RepositorioHistoriaExito> logger)
		{
			_db = db;
			_logger = logger;
		}

		#region Público
		public async Task<(IEnumerable<HistoriaPublicaDto> items, int total)> BuscarPublicoAsync(string? q, string? especie, int? anio, int pagina, int tamPagina)
		{
			// SQL en MAYÚSCULAS, alias CamelCase
			var where = new List<string> { "1=1" };
			var p = new DynamicParameters();

			if (!string.IsNullOrWhiteSpace(q))
			{
				where.Add("(UPPER(NOMBRE_MASCOTA) LIKE :Q OR UPPER(ADOPTANTE_NOMBRE) LIKE :Q OR UPPER(RESUMEN) LIKE :Q)");
				p.Add("Q", $"%{q.Trim().ToUpper()}%");
			}
			if (!string.IsNullOrWhiteSpace(especie))
			{
				where.Add("UPPER(ESPECIE) = :ESP");
				p.Add("ESP", especie.Trim().ToUpper());
			}
			if (anio.HasValue)
			{
				where.Add("ANIO = :ANIO");
				p.Add("ANIO", anio.Value);
			}

			var sqlBase = $@"
				SELECT
				  ID,
				  NOMBRE_MASCOTA AS NombreMascota,
				  ESPECIE,
				  ADOPTANTE_NOMBRE AS AdoptanteNombre,
				  RESUMEN,
				  RELATO_HTML AS RelatoHtml,
				  FECHA_ADOPCION AS FechaAdopcion,
				  ANIO,
				  FOTO_ANTES_RUTA AS FotoAntesUrl,
				  FOTO_DESPUES_RUTA AS FotoDespuesUrl,
				  SLUG,
				  FECHA_PUBLICACION
				FROM VW_HISTORIA_PUBLICA
				WHERE {string.Join(" AND ", where)}
				ORDER BY FECHA_PUBLICACION DESC NULLS LAST, ID DESC";

			var sqlPage = $@"
				SELECT * FROM (
				  SELECT t.*, ROW_NUMBER() OVER (ORDER BY 1) AS rn FROM ( {sqlBase} ) t
				) WHERE rn BETWEEN :INI AND :FIN";

			int ini = ((pagina <= 0 ? 1 : pagina) - 1) * (tamPagina <= 0 ? 12 : tamPagina) + 1;
			int fin = ini + (tamPagina <= 0 ? 12 : tamPagina) - 1;

			p.Add("INI", ini);
			p.Add("FIN", fin);

			var items = await _db.QueryAsync<HistoriaPublicaDto>(sqlPage, p);
			var total = await _db.ExecuteScalarAsync<int>($"SELECT COUNT(1) FROM ({sqlBase})", p);

			return (items, total);
		}

		public async Task<HistoriaPublicaDto?> ObtenerPublicoPorIdOSlugAsync(int? id, string? slug)
		{
			var sql = @"
				SELECT
				  ID,
				  NOMBRE_MASCOTA AS NombreMascota,
				  ESPECIE,
				  ADOPTANTE_NOMBRE AS AdoptanteNombre,
				  RESUMEN,
				  RELATO_HTML AS RelatoHtml,
				  FECHA_ADOPCION AS FechaAdopcion,
				  ANIO,
				  FOTO_ANTES_RUTA AS FotoAntesUrl,
				  FOTO_DESPUES_RUTA AS FotoDespuesUrl,
				  SLUG,
				  FECHA_PUBLICACION
				FROM VW_HISTORIA_PUBLICA
				WHERE (:ID IS NOT NULL AND ID=:ID) OR (:SLUG IS NOT NULL AND SLUG=:SLUG)
				FETCH FIRST 1 ROWS ONLY";
			return await _db.QueryFirstOrDefaultAsync<HistoriaPublicaDto>(sql, new { ID = id, SLUG = slug });
		}
		#endregion

		#region Backoffice
		public async Task<int> CrearAsync(HistoriaExito e)
		{
			var sql = @"
				INSERT INTO HISTORIA_EXITO
				(ID, MASCOTA_ID, NOMBRE_MASCOTA, ESPECIE, ADOPTANTE_NOMBRE, RESUMEN, RELATO_HTML, FECHA_ADOPCION,
				 FOTO_ANTES_RUTA, FOTO_DESPUES_RUTA, ESTADO, SLUG, FECHA_PUBLICACION, CREADO_POR, CREADO_EN, ELIMINADO)
				VALUES
				(SEQ_HISTORIA_EXITO.NEXTVAL, :MascotaId, :NombreMascota, :Especie, :AdoptanteNombre, :Resumen, :RelatoHtml, :FechaAdopcion,
				 :FotoAntesRuta, :FotoDespuesRuta, :Estado, :Slug, :FechaPublicacion, :CreadoPor, SYSDATE, 'N')
				RETURNING ID INTO :Id";
			var p = new DynamicParameters(e);
			p.Add("Id", dbType: DbType.Int32, direction: ParameterDirection.Output);
			await _db.ExecuteAsync(sql, p);
			return p.Get<int>("Id");
		}

		public async Task<bool> ActualizarAsync(HistoriaExito e)
		{
			var sql = @"
				UPDATE HISTORIA_EXITO
				SET MASCOTA_ID=:MascotaId, NOMBRE_MASCOTA=:NombreMascota, ESPECIE=:Especie,
					ADOPTANTE_NOMBRE=:AdoptanteNombre, RESUMEN=:Resumen, RELATO_HTML=:RelatoHtml,
					FECHA_ADOPCION=:FechaAdopcion, FOTO_ANTES_RUTA=:FotoAntesRuta, FOTO_DESPUES_RUTA=:FotoDespuesRuta,
					SLUG=:Slug, MODIFICADO_POR=:ModificadoPor, MODIFICADO_EN=SYSDATE
				WHERE ID=:Id AND ELIMINADO='N'";
			return (await _db.ExecuteAsync(sql, e)) > 0;
		}

		public async Task<bool> CambiarEstadoAsync(int id, string nuevoEstado, string? usuario)
		{
			var sql = @"
				UPDATE HISTORIA_EXITO
				SET ESTADO=:Estado,
					FECHA_PUBLICACION=CASE WHEN :Estado='PUBLICADA' THEN SYSDATE ELSE FECHA_PUBLICACION END,
					MODIFICADO_POR=:Usuario, MODIFICADO_EN=SYSDATE
				WHERE ID=:Id AND ELIMINADO='N'";
			return (await _db.ExecuteAsync(sql, new { Id = id, Estado = nuevoEstado, Usuario = usuario })) > 0;
		}

		public async Task<bool> EliminarLogicoAsync(int id, string? usuario)
		{
			var sql = @"
				UPDATE HISTORIA_EXITO
				SET ELIMINADO='S', MODIFICADO_POR=:Usuario, MODIFICADO_EN=SYSDATE
				WHERE ID=:Id AND ELIMINADO='N'";
			return (await _db.ExecuteAsync(sql, new { Id = id, Usuario = usuario })) > 0;
		}

		public async Task<(IEnumerable<HistoriaExito> items, int total)> BuscarAdminAsync(string? q, string? estado, int pagina, int tamPagina)
		{
			var where = new List<string> { "ELIMINADO='N'" };
			var p = new DynamicParameters();
			if (!string.IsNullOrWhiteSpace(q))
			{
				where.Add("(UPPER(NOMBRE_MASCOTA) LIKE :Q OR UPPER(ADOPTANTE_NOMBRE) LIKE :Q OR UPPER(RESUMEN) LIKE :Q)");
				p.Add("Q", $"%{q.Trim().ToUpper()}%");
			}
			if (!string.IsNullOrWhiteSpace(estado))
			{
				where.Add("ESTADO=:EST");
				p.Add("EST", estado.Trim().ToUpper());
			}

			var sqlBase = $@"
			SELECT
			  ID, MASCOTA_ID AS MascotaId, NOMBRE_MASCOTA AS NombreMascota, ESPECIE,
			  ADOPTANTE_NOMBRE AS AdoptanteNombre, RESUMEN, RELATO_HTML AS RelatoHtml,
			  FECHA_ADOPCION AS FechaAdopcion, ANIO,
			  FOTO_ANTES_RUTA AS FotoAntesRuta, FOTO_DESPUES_RUTA AS FotoDespuesRuta,
			  ESTADO, SLUG, FECHA_PUBLICACION AS FechaPublicacion,
			  CREADO_POR AS CreadoPor, CREADO_EN AS CreadoEn,
			  MODIFICADO_POR AS ModificadoPor, MODIFICADO_EN AS ModificadoEn,
			  ELIMINADO
			FROM HISTORIA_EXITO
			WHERE {string.Join(" AND ", where)}
			ORDER BY ID DESC";

			int ini = ((pagina <= 0 ? 1 : pagina) - 1) * (tamPagina <= 0 ? 20 : tamPagina) + 1;
			int fin = ini + (tamPagina <= 0 ? 20 : tamPagina) - 1;
			p.Add("INI", ini); p.Add("FIN", fin);

			var sqlPage = $@"
			SELECT * FROM (
			  SELECT t.*, ROW_NUMBER() OVER (ORDER BY 1) rn FROM ( {sqlBase} ) t
			) WHERE rn BETWEEN :INI AND :FIN";

			var items = await _db.QueryAsync<HistoriaExito>(sqlPage, p);
			var total = await _db.ExecuteScalarAsync<int>($"SELECT COUNT(1) FROM ({sqlBase})", p);
			return (items, total);
		}

		public Task<HistoriaExito?> ObtenerPorIdAsync(int id) =>
			_db.QueryFirstOrDefaultAsync<HistoriaExito>(@"
			SELECT
			  ID, MASCOTA_ID AS MascotaId, NOMBRE_MASCOTA AS NombreMascota, ESPECIE,
			  ADOPTANTE_NOMBRE AS AdoptanteNombre, RESUMEN, RELATO_HTML AS RelatoHtml,
			  FECHA_ADOPCION AS FechaAdopcion, ANIO,
			  FOTO_ANTES_RUTA AS FotoAntesRuta, FOTO_DESPUES_RUTA AS FotoDespuesRuta,
			  ESTADO, SLUG, FECHA_PUBLICACION AS FechaPublicacion,
			  CREADO_POR AS CreadoPor, CREADO_EN AS CreadoEn,
			  MODIFICADO_POR AS ModificadoPor, MODIFICADO_EN AS ModificadoEn,
			  ELIMINADO
			FROM HISTORIA_EXITO
			WHERE ID=:Id AND ELIMINADO='N'", new { Id = id });
		#endregion
	}
}
