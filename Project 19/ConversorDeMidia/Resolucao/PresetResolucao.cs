using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TvPlayerVideoConverter.Resolucao
{
    public sealed class PresetResolucao
    {

        public static readonly IReadOnlyList<PresetResolucao> Todos = new List<PresetResolucao>
        {
            new PresetResolucao("Otimizado HD Horizontal (1280x720)", 1280, 720),
            new PresetResolucao("Otimizado HD Vertical (720x1280)", 720, 1280),
            new PresetResolucao("Otimizado FHD Horizontal (1920x1080)", 1920, 1080),
            new PresetResolucao("Otimizado FHD Vertical (1080x1920)", 1080, 1920),
            new PresetResolucao("Otimizado 4K Horizontal (3840x2160)", 3840, 2160),
            new PresetResolucao("Otimizado 4K Vertical (2160x3840)", 2160, 3840),
        };

        public PresetResolucao(string nome, int largura, int altura)
        {
            Nome = nome;
            Largura = largura;
            Altura = altura;
        }

        public string Nome { get; }
        public int Largura { get; }
        public int Altura { get; }
        public bool Vertical => Altura > Largura;

        public static PresetResolucao Buscar(string nome)
        {
            foreach (PresetResolucao preset in Todos)
            {
                if (preset.Nome == nome)
                {
                    return preset;

                }
                
            }
            return null;
        }
    }
}
