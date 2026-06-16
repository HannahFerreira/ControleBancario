using ControleBancario.Model;

ContaCorrente cc = new ContaCorrente("João", 1000);
ContaEspecial ce = new ContaEspecial("Maria", 500, 1000);

cc.Transferir(ce, 200);

Console.WriteLine("Conta Corrente");
Console.WriteLine($"Titular: {cc.Titular}");
Console.WriteLine($"Saldo: {cc.Saldo}");

Console.WriteLine();

Console.WriteLine("Conta Especial");
Console.WriteLine($"Titular: {ce.Titular}");
Console.WriteLine($"Saldo: {ce.Saldo}");
Console.WriteLine($"Limite: {ce.Limite}");

ContaCaixinha caixinha = new ContaCaixinha("Pedro");

caixinha.Depositar(20);
caixinha.Sacar(10);

Console.WriteLine($"Saldo da caixinha: {caixinha.Saldo}");