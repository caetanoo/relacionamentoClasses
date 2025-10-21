// See https://aka.ms/new-console-template for more information

//Motorista

using relacionamentoClasses;

Motorista airton = new Motorista();
Motorista schumacher = new Motorista();
Motorista massa = new Motorista();

//Carro
carro ferrari = new carro();
carro mercedes = new carro();
carro fusca = new carro();

airton.Dirigir(ferrari);
airton.Dirigir(fusca);
schumacher.Dirigir(mercedes);
massa.Dirigir(fusca);

massa.saldo = 50000;

massa.comprar();
massa.Dirigir();


Console.WriteLine("Hello, World!");
