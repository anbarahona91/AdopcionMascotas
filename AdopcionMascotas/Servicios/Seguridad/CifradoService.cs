using AdopcionMascotas.Models;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace AdopcionMascotas.Servicios.Seguridad
{
	/// <summary>
	/// Servicio encargado de cifrar y descifrar cadenas utilizando el algoritmo AES.
	/// Utiliza una clave simétrica definida en la configuración del sistema.
	/// </summary>
	public class CifradoService
	{
		private readonly string _clave;

		/// <summary>
		/// Inicializa una nueva instancia del servicio de cifrado, utilizando la clave definida en las opciones de seguridad.
		/// </summary>
		/// <param name="options">Opciones que contienen la llave de cifrado del sistema.</param>
		public CifradoService(IOptions<SeguridadCorreoOptions> options)
		{
			_clave = options.Value.LlaveCifrado;
		}

		/// <summary>
		/// Cifra un texto plano utilizando AES con una clave simétrica y un IV generado aleatoriamente.
		/// </summary>
		/// <param name="textoPlano">Texto plano que se desea cifrar.</param>
		/// <returns>Cadena en base64 que representa el IV concatenado con el contenido cifrado.</returns>
		public string Cifrar(string textoPlano)
		{
			byte[] key = Encoding.UTF8.GetBytes(_clave.PadRight(32).Substring(0, 32));
			using var aes = Aes.Create();
			aes.Key = key;
			aes.GenerateIV();
			var iv = aes.IV;

			using var encryptor = aes.CreateEncryptor(aes.Key, iv);
			using var ms = new MemoryStream();
			using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
			using (var sw = new StreamWriter(cs))
				sw.Write(textoPlano);

			var resultado = Convert.ToBase64String(iv.Concat(ms.ToArray()).ToArray());
			return resultado;
		}

		/// <summary>
		/// Descifra un texto cifrado previamente con el método <see cref="Cifrar"/>.
		/// </summary>
		/// <param name="textoCifrado">Cadena en base64 que contiene el IV y el contenido cifrado.</param>
		/// <returns>Texto plano resultante de la operación de descifrado.</returns>
		public string Descifrar(string textoCifrado)
		{
			byte[] datos = Convert.FromBase64String(textoCifrado);
			byte[] iv = datos.Take(16).ToArray();
			byte[] contenido = datos.Skip(16).ToArray();
			byte[] key = Encoding.UTF8.GetBytes(_clave.PadRight(32).Substring(0, 32));

			using var aes = Aes.Create();
			aes.Key = key;
			aes.IV = iv;

			using var decryptor = aes.CreateDecryptor();
			using var ms = new MemoryStream(contenido);
			using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
			using var sr = new StreamReader(cs);
			return sr.ReadToEnd();
		}
	}

}
