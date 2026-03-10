


using prova;

Dev dev = new Dev();
Gerente gerente = new Gerente();


dev.Nome = "vaccari";
gerente.Nome = "Manu";


Console.WriteLine(" a bonificação do dev:" + dev.Nome + " é de");
dev.CalcularBonificação();

Console.WriteLine(" a bonificação do gerente:" + gerente.Nome + " é de");
gerente.CalcularBonificação();