using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Força_Bruta
{
    internal class Program
    {
        // Dicionários para armazenar os resultados por modo e tamanho
        static List<(string modo, int tamanho, bool encontrou, double tempo, long tentativas, double senhasPorSegundo, string estimativa)> resultados = new List<(string, int, bool, double, long, double, string)>();

        // Limite de tempo por tentativa (em segundos)
        const int LIMITE_TEMPO = 600;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Teste de Força Bruta ===");
            Console.Write("Informe a senha a ser quebrada: ");
            Cracker.Password = Console.ReadLine();

            // Modos a testar
            var modos = new List<(string nome, string caracteres)>
            {
                ("A - Somente Números", "0123456789"),
                ("B - Somente Letras Minúsculas", "abcdefghijklmnopqrstuvwxyz"),
                ("C - Somente Letras Maiúsculas", "ABCDEFGHIJKLMNOPQRSTUVWXYZ"),
                ("D - Letras Minúsculas + Maiúsculas + Números", "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789"),
                ("E - Letras, Números e Caracteres Especiais", "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*()-_=+[]{}|;:',.<>?/`~")
            };

            foreach (var modo in modos)
            {
                Console.WriteLine($"\n>> Quebrando no modo: {modo.nome}");
                Cracker.CaracteresPermitidos = modo.caracteres;

                bool excedeuTempo = false;
                for (int tamanho = 1; tamanho <= 8; tamanho++) // você pode ajustar esse limite
                {
                    if (excedeuTempo) break;

                    Stopwatch sw = Stopwatch.StartNew();
                    Cracker.QuebrarSenha(tamanho, LIMITE_TEMPO);
                    sw.Stop();

                    double tempoGasto = sw.Elapsed.TotalSeconds;
                    long tentativas = Cracker.Tentativas;
                    bool encontrou = Cracker.Encontrado;
                    double senhasPorSegundo = tentativas / (tempoGasto > 0 ? tempoGasto : 1);
                    string estimativa = "";

                    if (!encontrou && tempoGasto >= LIMITE_TEMPO)
                    {
                        excedeuTempo = true;
                        estimativa = Cracker.EstimarTempoExponencial(tempoGasto, 1);
                        Console.WriteLine($"❌ Tempo excedido para tamanho {tamanho}. Estimando tempo para {tamanho + 1} caracteres...");
                        Console.WriteLine($"⏳ Estimativa de tempo para tamanho {tamanho + 1}: {estimativa}");
                    }

                    if (encontrou)
                    {
                        Console.WriteLine($"✅ Senha encontrada: {Cracker.SenhaEncontrada} em {tempoGasto:F2}s com {tentativas} tentativas.");
                        resultados.Add((modo.nome, tamanho, encontrou, tempoGasto, tentativas, senhasPorSegundo, estimativa));
                        break;
                    }

                    resultados.Add((modo.nome, tamanho, encontrou, tempoGasto, tentativas, senhasPorSegundo, estimativa));
                }
            }

            ExibirTabela();
            Console.WriteLine("\nPressione qualquer tecla para sair.");
            Console.ReadKey();
        }

        static void ExibirTabela()
        {
            Console.WriteLine("\n\n=== RESULTADOS ===");
            Console.WriteLine("{0,-40} {1,7} {2,10} {3,12} {4,12} {5,15} {6,20}", "Modo", "Tamanho", "Encontrou", "Tempo(s)", "Tentativas", "Senha/s", "Estimativa");
            Console.WriteLine(new string('-', 120));
            foreach (var r in resultados)
            {
                Console.WriteLine("{0,-40} {1,7} {2,10} {3,12:F2} {4,12} {5,15:F2} {6,20}",
                    r.modo, r.tamanho, r.encontrou ? "Sim" : "Não", r.tempo, r.tentativas, r.senhasPorSegundo, r.estimativa);
            }
        }
    }
}
