// Repositorios/RepositorioRefugio.cs
using AdopcionMascotas.Interfaces;
using AdopcionMascotas.Models;
using AdopcionMascotas.Models.ViewModels;
using Dapper;
using System.Data;

namespace AdopcionMascotas.Repositorios
{
	/// <summary>
	/// Repositorio para gestión de refugios (lecturas públicas y CRUD de backoffice).
	/// </summary>
	/// <remarks>
	/// Las lecturas públicas pueden apoyarse en la vista VW_REFUGIO_PUBLICO.
	/// </remarks>
	public class RepositorioRefugio : IRepositorioRefugio
	{
		private readonly IDbConnection _db;
		private readonly ILogger<RepositorioRefugio> _logger;

		public RepositorioRefugio(IDbConnection db, ILogger<RepositorioRefugio> logger)
		{
			_db = db;
			_logger = logger;
		}

		/// <inheritdoc/>
		public async Task<(IEnumerable<RefugioListadoViewModel> Items, int Total)> BuscarPaginadoAsync(string? q, string? estado, int pagina, int tamanoPagina)
		{
			// // Búsqueda segura con filtros. Paginación con ROWNUM analógico.
			var filtros = new List<string> { "ELIMINADO = 0" };
			var p = new DynamicParameters();

			if (!string.IsNullOrWhiteSpace(q))
			{
				filtros.Add("(UPPER(NOMBRE) LIKE :Q OR UPPER(ALIAS_PUBLICO) LIKE :Q OR UPPER(EMAIL) LIKE :Q)");
				p.Add(":Q", $"%{q.Trim().ToUpper()}%");
			}
			if (!string.IsNullOrWhiteSpace(estado) && estado != "TODOS")
			{
				filtros.Add("ESTADO = :ESTADO");
				p.Add(":ESTADO", estado);
			}

			var where = filtros.Count > 0 ? $"WHERE {string.Join(" AND ", filtros)}" : "";

			var sqlCount = $@"
                SELECT COUNT(1)
                FROM REFUGIO
                {where}";
			var total = await _db.ExecuteScalarAsync<int>(sqlCount, p);

			var desde = (pagina - 1) * tamanoPagina + 1;
			var hasta = pagina * tamanoPagina;

			var sql = $@"
                SELECT * FROM (
                    SELECT
                      r.ID_REFUGIO      AS ""Id"",
                      r.NOMBRE          AS ""Nombre"",
                      r.ALIAS_PUBLICO   AS ""AliasPublico"",
                      r.ESTADO          AS ""Estado"",
                      r.TELEFONO        AS ""Telefono"",
                      r.EMAIL           AS ""Email"",
                      r.LOGO_RUTA       AS ""LogoRuta"",
                      r.CAPACIDAD_ANIMAL AS ""CapacidadAnimal"",
                      r.FECHA_CREA      AS ""FechaCrea"",
                      ROW_NUMBER() OVER (ORDER BY r.FECHA_CREA DESC) AS rn
                    FROM REFUGIO r
                    {where}
                )
                WHERE rn BETWEEN :DESDE AND :HASTA";

			p.Add(":DESDE", desde);
			p.Add(":HASTA", hasta);

			var items = await _db.QueryAsync<RefugioListadoViewModel>(sql, p);
			return (items, total);
		}

		/// <inheritdoc/>
		public async Task<Refugio?> ObtenerPorIdAsync(int id)
		{
			const string sql = @"
                SELECT
                  r.ID_REFUGIO          AS ""Id"",
                  r.NOMBRE              AS ""Nombre"",
                  r.ALIAS_PUBLICO       AS ""AliasPublico"",
                  r.DESCRIPCION         AS ""Descripcion"",
                  r.TELEFONO            AS ""Telefono"",
                  r.EMAIL               AS ""Email"",
                  r.SITIO_WEB           AS ""SitioWeb"",
                  r.DIRECCION           AS ""Direccion"",
                  r.DEPARTAMENTO     AS ""Departamento"",
                  r.MUNICIPIO        AS ""Municipio"",
                  r.CAPACIDAD_ANIMAL    AS ""CapacidadAnimal"",
                  r.ESTADO              AS ""Estado"",
                  r.LOGO_RUTA           AS ""LogoRuta"",
                  r.FACEBOOK_URL        AS ""FacebookUrl"",
                  r.INSTAGRAM_URL       AS ""InstagramUrl"",
                  r.WHATSAPP            AS ""Whatsapp"",
                  r.USUARIO_CREA        AS ""UsuarioCrea"",
                  r.FECHA_CREA          AS ""FechaCrea"",
                  r.USUARIO_MODIFICA    AS ""UsuarioModifica"",
                  r.FECHA_MODIFICA      AS ""FechaModifica"",
                  CASE WHEN r.ELIMINADO=1 THEN 1 ELSE 0 END AS ""Eliminado""
                FROM REFUGIO r
                WHERE r.ID_REFUGIO = :ID";
			return await _db.QueryFirstOrDefaultAsync<Refugio>(sql, new { ID = id });
		}

		/// <inheritdoc/>
		public async Task<int> CrearAsync(Refugio e)
		{
			const string sql = @"
                INSERT INTO REFUGIO
                (ID_REFUGIO, NOMBRE, ALIAS_PUBLICO, DESCRIPCION, TELEFONO, EMAIL, SITIO_WEB, DIRECCION,
                 DEPARTAMENTO, MUNICIPIO, CAPACIDAD_ANIMAL, ESTADO, LOGO_RUTA, FACEBOOK_URL, INSTAGRAM_URL, WHATSAPP,
                 USUARIO_CREA, FECHA_CREA, ELIMINADO)
                VALUES
                (SEQ_REFUGIO.NEXTVAL, :NOMBRE, :ALIAS_PUBLICO, :DESCRIPCION, :TELEFONO, :EMAIL, :SITIO_WEB, :DIRECCION,
                 :DEPARTAMENTO, :MUNICIPIO, :CAPACIDAD_ANIMAL, :ESTADO, :LOGO_RUTA, :FACEBOOK_URL, :INSTAGRAM_URL, :WHATSAPP,
                 :USUARIO_CREA, SYSDATE, 0)
                RETURNING ID_REFUGIO INTO :NEW_ID";

			var p = new DynamicParameters(new
			{
				NOMBRE = e.Nombre,
				ALIAS_PUBLICO = e.AliasPublico,
				DESCRIPCION = e.Descripcion,
				TELEFONO = e.Telefono,
				EMAIL = e.Email,
				SITIO_WEB = e.SitioWeb,
				DIRECCION = e.Direccion,
				DEPARTAMENTO = e.Departamento,
				MUNICIPIO = e.Municipio,
				CAPACIDAD_ANIMAL = e.CapacidadAnimal,
				ESTADO = e.Estado,
				LOGO_RUTA = e.LogoRuta,
				FACEBOOK_URL = e.FacebookUrl,
				INSTAGRAM_URL = e.InstagramUrl,
				WHATSAPP = e.Whatsapp,
				USUARIO_CREA = e.UsuarioCrea
			});
			p.Add(":NEW_ID", dbType: DbType.Int32, direction: ParameterDirection.Output);

			await _db.ExecuteAsync(sql, p);
			return p.Get<int>(":NEW_ID");
		}

		/// <inheritdoc/>
		public async Task<bool> ActualizarAsync(Refugio e)
		{
			const string sql = @"
                UPDATE REFUGIO SET
                  NOMBRE = :NOMBRE,
                  ALIAS_PUBLICO = :ALIAS_PUBLICO,
                  DESCRIPCION = :DESCRIPCION,
                  TELEFONO = :TELEFONO,
                  EMAIL = :EMAIL,
                  SITIO_WEB = :SITIO_WEB,
                  DIRECCION = :DIRECCION,
                  DEPARTAMENTO = :DEPARTAMENTO,
                  MUNICIPIO = :MUNICIPIO,
                  CAPACIDAD_ANIMAL = :CAPACIDAD_ANIMAL,
                  ESTADO = :ESTADO,
                  LOGO_RUTA = :LOGO_RUTA,
                  FACEBOOK_URL = :FACEBOOK_URL,
                  INSTAGRAM_URL = :INSTAGRAM_URL,
                  WHATSAPP = :WHATSAPP,
                  USUARIO_MODIFICA = :USR,
                  FECHA_MODIFICA = SYSDATE
                WHERE ID_REFUGIO = :ID AND ELIMINADO = 0";
			var rows = await _db.ExecuteAsync(sql, new
			{
				NOMBRE = e.Nombre,
				ALIAS_PUBLICO = e.AliasPublico,
				DESCRIPCION = e.Descripcion,
				TELEFONO = e.Telefono,
				EMAIL = e.Email,
				SITIO_WEB = e.SitioWeb,
				DIRECCION = e.Direccion,
				DEPARTAMENTO = e.Departamento,
				MUNICIPIO = e.Municipio,
				CAPACIDAD_ANIMAL = e.CapacidadAnimal,
				ESTADO = e.Estado,
				LOGO_RUTA = e.LogoRuta,
				FACEBOOK_URL = e.FacebookUrl,
				INSTAGRAM_URL = e.InstagramUrl,
				WHATSAPP = e.Whatsapp,
				USR = e.UsuarioModifica,
				ID = e.Id
			});
			return rows > 0;
		}

		/// <inheritdoc/>
		public async Task<bool> CambiarEstadoAsync(int id, string nuevoEstado, string usuario)
		{
			const string sql = @"
                UPDATE REFUGIO
                SET ESTADO = :ESTADO,
                    USUARIO_MODIFICA = :USR,
                    FECHA_MODIFICA = SYSDATE
                WHERE ID_REFUGIO = :ID AND ELIMINADO = 0";
			var rows = await _db.ExecuteAsync(sql, new { ESTADO = nuevoEstado, USR = usuario, ID = id });
			return rows > 0;
		}

		/// <inheritdoc/>
		public async Task<bool> EliminarLogicoAsync(int id, string usuario)
		{
			const string sql = @"
                UPDATE REFUGIO
                SET ELIMINADO = 1,
                    USUARIO_MODIFICA = :USR,
                    FECHA_MODIFICA = SYSDATE
                WHERE ID_REFUGIO = :ID AND ELIMINADO = 0";
			var rows = await _db.ExecuteAsync(sql, new { ID = id, USR = usuario });
			return rows > 0;
		}

		/// <inheritdoc/>
		public async Task<bool> ExisteNombreAsync(string nombre, int? excluirId = null)
		{
			var sql = @"SELECT COUNT(1) FROM REFUGIO WHERE UPPER(NOMBRE)=:N AND ELIMINADO=0";
			var p = new DynamicParameters(new { N = nombre.Trim().ToUpper() });
			if (excluirId.HasValue)
			{
				sql += " AND ID_REFUGIO <> :EXC";
				p.Add(":EXC", excluirId.Value);
			}
			var c = await _db.ExecuteScalarAsync<int>(sql, p);
			return c > 0;
		}

		/// <inheritdoc/>
		public async Task<bool> ExisteEmailAsync(string email, int? excluirId = null)
		{
			if (string.IsNullOrWhiteSpace(email)) return false;
			var sql = @"SELECT COUNT(1) FROM REFUGIO WHERE UPPER(EMAIL)=:E AND ELIMINADO=0";
			var p = new DynamicParameters(new { E = email.Trim().ToUpper() });
			if (excluirId.HasValue)
			{
				sql += " AND ID_REFUGIO <> :EXC";
				p.Add(":EXC", excluirId.Value);
			}
			var c = await _db.ExecuteScalarAsync<int>(sql, p);
			return c > 0;
		}

		/// <inheritdoc/>
		public async Task<IEnumerable<(int Id, string Nombre)>> ObtenerListadoSelectAsync()
		{
			const string sql = @"
                SELECT ID_REFUGIO AS ""Id"", NOMBRE AS ""Nombre""
                FROM REFUGIO
                WHERE ELIMINADO = 0 AND ESTADO = 'ACTIVO'
                ORDER BY NOMBRE";
			return await _db.QueryAsync<(int Id, string Nombre)>(sql);
		}
	}
}
