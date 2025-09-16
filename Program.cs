// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, P.Diddy!");

Televisao tv = new Televisao(55f);
Console.WriteLine($"A tv tem o tamanho  {tv.Tamanho}");

tv.AumentarVolume();
Console.WriteLine($"Volume {tv.Volume}");

tv.Ligar();
tv.Desligar();