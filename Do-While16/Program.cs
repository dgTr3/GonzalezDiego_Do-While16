Console.WriteLine("Pedir contraseña correcta");
string pass;
do
{
    Console.WriteLine("Ingrese contraseña: ");
    pass = Console.ReadLine();
}
while (pass != "1234");
Console.WriteLine("Acceso correcto");