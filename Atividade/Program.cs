

using System;

namespace Atividade

{

    class Program

    {

        static void Main(string[] args)

        {

            Console.WriteLine("Informe o Nome: ");

            string var_nome = Console.ReadLine();
 
            Console.WriteLine("Informe o Endereço: ");

            string var_endereco = Console.ReadLine();
 
            Console.WriteLine("Digite (f) para Pessoa Física ou (j) para Jurídica: ");

            string var_tipo = Console.ReadLine();
 
            if (var_tipo == "f")

            {

                Pessoa_Fisica pf = new Pessoa_Fisica();

                pf.nome = var_nome;

                pf.endereco = var_endereco;

                Console.WriteLine("Informe o CPF: ");

                pf.cpf = Console.ReadLine();

                Console.WriteLine("Inform o RG: ");

                pf.rg = Console.ReadLine();

                Console.WriteLine("Informar o valor de compra: ");

                float val_pag = float.Parse(Console.ReadLine());

                pf.Pagar_Imposto(val_pag);

                Console.WriteLine($"Nome: {pf.nome}, Total a Pagar: R$ {pf.total}");

            }

            else if (var_tipo == "j")

            {

                Pessoa_Juridica pj = new Pessoa_Juridica();

                pj.nome = var_nome;

                pj.endereco = var_endereco;

                Console.WriteLine("Informe o CNPJ: ");

                pj.cnpj = Console.ReadLine();

                Console.WriteLine("Informe a IE: ");

                pj.ie = Console.ReadLine();

                Console.WriteLine("Informe o valor de compra: ");

                float val_pag = float.Parse(Console.ReadLine());

                pj.Pagar_Imposto(val_pag);

                Console.WriteLine($"Nome: {pj.nome}, Total a Pagar:R$ {pj.total}");

            }

        }
 
    }

}
 