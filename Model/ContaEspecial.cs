using System;
using System.Collections.Generic;
using System.Text;

namespace ControleBancario.Model
{
    public class ContaEspecial : Conta
    {
        public double Limite { get; set; }

        public ContaEspecial(string titular, double saldoInicial, double limite)
            : base(titular, saldoInicial)
        {
            Limite = limite;
        }

        public override void Sacar(double valor)
        {
            if (valor <= Saldo + Limite)
                Saldo -= valor;
        }
    }
}