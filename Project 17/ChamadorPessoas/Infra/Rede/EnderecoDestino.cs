using System;
using System.Linq;
using System.Net;
using ChamadorPessoas.Core.Classes;

namespace ChamadorPessoas.Infra.Rede
{
    public static class EnderecoDestino
    {
        private const char SEPARADOR_OCTETO = '.';
        private const int QUANTIDADE_OCTETOS = 4;
        private const string OCTETO_BROADCAST = "255";

        public static IPAddress Resolver(ConfiguracaoGuiche configuracao)
        {
            if (string.IsNullOrEmpty(configuracao.Gateway))
            {
                return Interpretar(configuracao.Broadcast, true);
            }

            return Interpretar(configuracao.Gateway, false);
        }

        private static IPAddress Interpretar(string texto, bool trocarUltimoOcteto)
        {
            var octetos = (texto ?? string.Empty).Split(SEPARADOR_OCTETO)
                                                 .Select(octeto => octeto.Trim().Replace(" ", string.Empty))
                                                 .ToArray();

            if (octetos.Length != QUANTIDADE_OCTETOS)
            {
                throw FormatoInvalido(texto);
            }

            if (trocarUltimoOcteto)
            {
                octetos[QUANTIDADE_OCTETOS - 1] = OCTETO_BROADCAST;
            }

            IPAddress endereco;
            if (!IPAddress.TryParse(string.Join(SEPARADOR_OCTETO.ToString(), octetos), out endereco))
            {
                throw FormatoInvalido(texto);
            }

            return endereco;
        }

        private static FormatException FormatoInvalido(string texto)
        {
            return new FormatException("Formato de gateway inválido: " + texto);
        }
    }
}
