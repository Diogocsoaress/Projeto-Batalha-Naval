using System;

namespace BatalhaNaval
{
    public static class Help
    {
        public static void Print()
        {
            Console.WriteLine("===== BATALHA NAVAL 2024 =====");
            Console.WriteLine("Comandos disponíveis:");
            Console.WriteLine(" RJ Nome           -> Registar jogador");
            Console.WriteLine(" EJ Nome           -> Remover jogador");
            Console.WriteLine(" LJ                -> Listar jogadores");
            Console.WriteLine(" IJ Nome Nome      -> Iniciar jogo");
            Console.WriteLine(" IC                -> Iniciar combate");
            Console.WriteLine(" D Nome [Nome]     -> Desistir");
            Console.WriteLine(" CN Nome Tipo L C O-> Colocar navio");
            Console.WriteLine(" RN Nome L C       -> Remover navio");
            Console.WriteLine(" T Nome L C        -> Disparar tiro");
            Console.WriteLine(" V                 -> Visualizar resultado");
            Console.WriteLine(" (linha vazia)     -> Termina o programa");
            Console.WriteLine("------------------------------");
            Console.WriteLine("TIPOS DE NAVIO:");
            Console.WriteLine(" Código  Nome            Tamanho  Quantidade");
            Console.WriteLine("   L     Lancha             1         4");
            Console.WriteLine("   S     Submarino          2         3");
            Console.WriteLine("   F     Fragata            3         2");
            Console.WriteLine("   C     Cruzador           4         1");
            Console.WriteLine("   P     Porta-Aviões       5         1");
            Console.WriteLine("------------------------------");
            Console.WriteLine("INSTRUÇÃO PARA COLOCAR NAVIOS (CN):");
            Console.WriteLine(" CN Nome Tipo Linha Coluna [Orientação]");
            Console.WriteLine(" - Nome: nome do jogador");
            Console.WriteLine(" - Tipo: código do navio (L, S, F, C, P)");
            Console.WriteLine(" - Linha: número de 1 a 10");
            Console.WriteLine(" - Coluna: letra de A a J");
            Console.WriteLine(" - Orientação: N, S, E, O (apenas obrigatória para navios maiores que 1)");
            Console.WriteLine("Exemplo: CN Ana S 5 B E");
            Console.WriteLine("         (coloca um Submarino com 2 posições da linha 5B para Este)");
            Console.WriteLine("==============================\n");
        }
    }
}
