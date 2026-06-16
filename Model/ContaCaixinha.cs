using System;
using System.Collections.Generic;
using System.Text;

namespace ControleBancario.Model;

public class ContaCaixinha : Conta
{
    public ContaCaixinha(string titular, double saldo)
        : base(titular, saldo)
    {
    }

    public ContaCaixinha(string titular)
        : base(titular)
    {
    }

    public override void Depositar(double valor)
    {
        if (valor >= 1.0)
        {
            Saldo += valor + 1.0;
        }
    }

    public override void Sacar(double valor)
    {
        if (valor + 5.0 <= Saldo)
        {
            Saldo -= (valor + 5.0);
        }
    }
}