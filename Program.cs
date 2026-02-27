using System;
using System.Numerics;
using System.Security.AccessControl;
using System.Text.RegularExpressions;

public struct historico
{
    public long n1;
    public long n2;
    public int escolha;
    public long resultado;

}

class Historico
{

    private static List<historico> historicoArray = new List<historico>();
    public static void Salvar(long newN1, long newN2, int esc, long newResultado)
    {

        historico hist;
        hist.n1 = newN1;
        hist.n2 = newN2;
        hist.escolha = esc;
        hist.resultado = newResultado;

        historicoArray.Add(hist);

    }

    public static void MostrarHistorico()
    {
        foreach(historico hist in historicoArray)
        {
            string escString = "";
            if(hist.escolha == 1)
            {
                escString = "+";
            }
            else if (hist.escolha == 2)
            {
                escString = "-";
            }
            else if (hist.escolha == 3)
            {
                escString = "x";
            }
            else if (hist.escolha == 4)
            {
                escString = ":";
            }

            Console.WriteLine($"{hist.n1} {escString} {hist.n2} = {hist.resultado}");
        }
    }
}

class Calculo{
    
    public static long Soma(long n1, long n2){
        return n1 + n2;
    }
    
    public static long Subtracao(long n1, long n2){
        return n1 - n2;
    }
    
    public static long Multiplicacao(long n1, long n2){
        return n1 * n2;
    }
    
    public static unsafe long Divisao(long n1, long n2){
        
        long tempResult;
        
        while(true){
            try{
                tempResult = n1/n2;
                return tempResult;
            }catch(FormatException){ // o catch não está funcionando
                Console.WriteLine("Erro na divisão");
            }
        }
        
        return 1; // tenho que arrumar isso aqui
    }
    
    
}

class ReceberValores{
    
    public static int qtdVezesUsadas = 1;
    
    /*
        para usar ponteiros é necessário usar a palavra-chave 'unsafe' 
    como é possivel ver abaixo
    */
    
    
    public static int ReceberTipoConta (){
        
        Console.WriteLine("Digite o tipo de conta que você deseja realizar:");
        Console.WriteLine("1-Soma.");
        Console.WriteLine("2-Subtração.");
        Console.WriteLine("3-Multiplicação.");
        Console.WriteLine("4-Divisão.");
    
        while(true){
            int escolha;
            try{
                escolha = Int32.Parse(Console.ReadLine());
                
                if(escolha < 1 || escolha > 4){
                Console.WriteLine("Valores inválidos, por favor, digite novamente");
                }else{
                    Console.WriteLine("----------------------------------------------------");
                    return escolha;
                }
                
            }catch(FormatException){
                Console.WriteLine("Erro!!! Entrada inválida, digite novamente.");
            }
            
        }
        

        

    }
    
    public static string ReceberEscolhaInicial()
    {
        while (true)
        {
            string tempEsc;
            Console.WriteLine("Digite a sua escolha:");
            Console.WriteLine("1-Mostrar Histórico.");
            Console.WriteLine("2-Realizar calculos.");
            tempEsc = Console.ReadLine();
            if(tempEsc.Contains("1"))
            {
                return tempEsc;
            }
            else if (tempEsc.Contains("2"))
            {
                return tempEsc;
            }
            else
            {
                Console.WriteLine("Entrada inválida, digite novamente");
            }
        }
    }

    public static bool ReceberConinuacao()
    {

        
        string escolha;
       

        Console.WriteLine("Deseja realizar mais uma operação ? (s ou n)");
        escolha = Console.ReadLine();
        
       

        if(escolha.Contains("N") || escolha.Contains("n"))
        {
            Limpar();
            Console.WriteLine("----------------------------------------------------");
            return false;
        }


        Limpar();
        return true;
    }
    
    public static unsafe void ReceberNumero(long* num){
        while(true){
            
            Console.WriteLine($"Digite o {qtdVezesUsadas}º numero");
        
            try{
                // para usar ponteiros também é necessário usar um asterisco
                // quando se vai dar um valor ao ponteiro
                
                *num = Int64.Parse(Console.ReadLine());
                
                qtdVezesUsadas++; // isso serve para perguntar o numero certo.
                Console.WriteLine("----------------------------------------------------");
                break;
            }catch(FormatException){
                
                Console.WriteLine("Erro! Não foi possivel fazer receber o valor.");
              
            }
        }
    }
    
    // método apenas para limpar variaveis
    public static void Limpar(){
        qtdVezesUsadas = 1; 
    }
    
}

class Program {
    
    
  static unsafe void Main() {
    

    Console.WriteLine("----------------------------------------------------");    
    Console.WriteLine("Bem vindo a calculadora potente!");
    Console.WriteLine("----------------------------------------------------");


        while (true)
        {

            string escolhaInicial = ReceberValores.ReceberEscolhaInicial();

            if (escolhaInicial.Contains("1"))
            {
                Historico.MostrarHistorico();
            }
            else
            {
                while (true)
                {
                    long n1,n2;
                    int escolha;
                    long resultado = 0;
                    
                    
                    escolha = ReceberValores.ReceberTipoConta();
                    
                    // para passar valores em ponteiro ou simplismente referenciar um ponteiro
                    // no código é necessário usar o &
                    ReceberValores.ReceberNumero(&n1);
                    ReceberValores.ReceberNumero(&n2);
                    
                    ReceberValores.Limpar(); // zerar variaveis


                    if(escolha == 1)
                    {
                        resultado = Calculo.Soma(n1,n2);
                    }
                    else if (escolha == 2)
                    {
                        resultado = Calculo.Subtracao(n1,n2);
                    }
                    else if (escolha == 3)
                    {
                        resultado = Calculo.Multiplicacao(n1,n2);
                    }
                    else if (escolha == 4)
                    {
                        resultado = Calculo.Divisao(n1,n2);
                    }

                    // salvando o histórico
                    Historico.Salvar(n1,n2,escolha,resultado);
                    


                    Console.WriteLine("----------------------Resultado--------------------");
                    Console.WriteLine(resultado);
                    Console.WriteLine("----------------------------------------------------");
                    
                    bool escolhaContinuacao = ReceberValores.ReceberConinuacao();
                
                    if (!escolhaContinuacao)
                    {
                        Console.WriteLine("Obrigado por utilizar a Calculadora!");
                        break;
                    }
                }
            }
        } 
  
    // falta saber escolher o calculo e exibir na tela.
    
    

    
    
  }
}