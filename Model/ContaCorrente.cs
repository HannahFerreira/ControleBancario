using System;
using System.Collections.Generic;
using System.Text;

namespace ControleBancario.Model
{
    public class ContaCorrente : Conta
    {
        public ContaCorrente(string titular, double saldoInicial)
            : base(titular, saldoInicial)
        {
        }
    }
}