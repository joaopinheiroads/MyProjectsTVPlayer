using System;
using System.Security.Cryptography;
using System.Text;
using ChamadorPessoas.Core.Interfaces;
using Microsoft.Win32;

namespace ChamadorPessoas.Infra.Licenca
{
    public class IdentificadorDeMaquinaWindows : IIdentificadorDeMaquina
    {
        public const string MENSAGEM_SEM_MACHINE_GUID = "Não foi possível identificar este dispositivo.";

        private const string CHAVE_DO_REGISTRO = @"SOFTWARE\Microsoft\Cryptography";
        private const string VALOR_MACHINE_GUID = "MachineGuid";
        private const string PREFIXO_DO_HASH = "ChamadorPessoas:";

        private readonly Func<string> _lerMachineGuid;

        public IdentificadorDeMaquinaWindows()
            : this(LerDoRegistro)
        {
        }

        public IdentificadorDeMaquinaWindows(Func<string> lerMachineGuid)
        {
            if (lerMachineGuid == null)
            {
                throw new ArgumentNullException(nameof(lerMachineGuid));
            }

            _lerMachineGuid = lerMachineGuid;
        }

        public string Obter()
        {
            var machineGuid = _lerMachineGuid();
            if (string.IsNullOrWhiteSpace(machineGuid))
            {
                throw new InvalidOperationException(MENSAGEM_SEM_MACHINE_GUID);
            }

            return Hash(PREFIXO_DO_HASH + machineGuid.Trim().ToLowerInvariant());
        }

        private static string LerDoRegistro()
        {
#if NET5_0_OR_GREATER
            if (!OperatingSystem.IsWindows())
            {
                throw new PlatformNotSupportedException();
            }
#endif
            using (var raiz = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
            using (var chave = raiz.OpenSubKey(CHAVE_DO_REGISTRO))
            {
                return chave == null ? null : chave.GetValue(VALOR_MACHINE_GUID) as string;
            }
        }

        private static string Hash(string texto)
        {
            using (var algoritmo = SHA256.Create())
            {
                var bytes = algoritmo.ComputeHash(Encoding.UTF8.GetBytes(texto));
                return BitConverter.ToString(bytes).Replace("-", string.Empty).ToLowerInvariant();
            }
        }
    }
}
