using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace prova
{
    public abstract class Funcionario
    {
        public string Nome { get; set; }
        private string CPF { get; set; }
        private float salario { get; set; }
        private int registro { get; set; }


        public void BaterPonto()
        {
            Console.WriteLine("o ponto foi batido");
        }

        public void ReceberPagamento()
        {
            Console.WriteLine("o ponto foi batido");
        }

public abstract void CalcularBonificação();
      

    }

}