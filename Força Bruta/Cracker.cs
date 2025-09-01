using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Força_Bruta
{
    internal class Cracker
    {
        public static string Password = "";
        public static long Tentativas = 0;
        public static bool Encontrado = false;

        public static string CaracteresPermitidos = "";
        public static string SenhaEncontrada = "";

        public static string QuebrarSenha(int tamanhoMaximo, int tempoLimiteSegundos)
        {
            Tentativas = 0;
            Encontrado = false;
            SenhaEncontrada = "";

            Stopwatch timer = Stopwatch.StartNew();

            for (int tamanho = 1; tamanho <= tamanhoMaximo; tamanho++)
            {
                if (Encontrado || timer.Elapsed.TotalSeconds > tempoLimiteSegundos)
                    break;

                Parallel.For(0, CaracteresPermitidos.Length, (i, state) =>
                {
                    if (Encontrado || timer.Elapsed.TotalSeconds > tempoLimiteSegundos)
                    {
                        state.Stop();
                        return;
                    }

                    char[] tentativa = new char[tamanho];
                    tentativa[0] = CaracteresPermitidos[i];

                    TentarCombinar(tentativa, 1, tamanho, timer, tempoLimiteSegundos);
                });
            }

            timer.Stop();
            return SenhaEncontrada;
        }

        private static void TentarCombinar(char[] tentativa, int posicaoAtual, int tamanhoAlvo, Stopwatch timer, int tempoLimite)
        {
            if (Encontrado || timer.Elapsed.TotalSeconds > tempoLimite)
                return;

            if (posicaoAtual == tamanhoAlvo)
            {
                Tentativas++;
                string tentativaStr = new string(tentativa);
                if (tentativaStr == Password)
                {
                    Encontrado = true;
                    SenhaEncontrada = tentativaStr;
                }
                return;
            }

            for (int i = 0; i < CaracteresPermitidos.Length; i++)
            {
                if (Encontrado || timer.Elapsed.TotalSeconds > tempoLimite)
                    break;

                tentativa[posicaoAtual] = CaracteresPermitidos[i];
                TentarCombinar(tentativa, posicaoAtual + 1, tamanhoAlvo, timer, tempoLimite);
            }
        }

        /// <summary>
        /// Estima o tempo para a próxima tentativa com um caractere a mais,
        /// assumindo crescimento exponencial com base no número de caracteres permitidos.
        /// </summary>
        /// <param name="tempoAnteriorSegundos">Tempo gasto na última tentativa (em segundos)</param>
        /// <param name="saltos">Quantos caracteres a mais quer estimar (default 1)</param>
        /// <returns>String formatada com estimativa em horas e minutos</returns>
        public static string EstimarTempoExponencial(double tempoAnteriorSegundos, int saltos = 1)
        {
            double baseCaracteres = CaracteresPermitidos.Length;
            double tempoEstimado = tempoAnteriorSegundos * Math.Pow(baseCaracteres, saltos);

            TimeSpan ts = TimeSpan.FromSeconds(tempoEstimado);
            return $"{ts.TotalHours:F2}h (~{(int)ts.TotalMinutes} min)";
        }
    }
}
