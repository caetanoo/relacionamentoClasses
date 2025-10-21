using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace relacionamentoClasses
{
    internal class Motorista
    {
        string nome;
        int id;
        string habilidade;
        int idade;

        carro meuCarro;

        public int saldo { get; set; }

        public void Dirigir(carro umCarro)
        {
           umCarro.id = 8;
        }

        
        public void Dirigir()
        {
            meuCarro.id = 9;
        }

        public void comprar() { 
            if(this.saldo <= 20000) {
                carro carro = new carro();
                carro.modelo = "palio";
                meuCarro=carro;

        }else if(this.saldo > 20000 && this.saldo <= 50000)
            {
                carro carro1 = new carro();
                carro.Modelo = "Sandero";
                meuCarro = carro;

            }
            else if (this.saldo >50000 && this.saldo <= 90000)
            {
                carro carro2 = new carro();
                carro.Modelo = "Mercedes";
                meuCarro = carro;

            }
            else {
                carro carro3 = new carro();
                carro.Modelo = "BMW";
                meuCarro = carro;
            }

        /*
        20000
        50000
        90000
        300000
        */
}
