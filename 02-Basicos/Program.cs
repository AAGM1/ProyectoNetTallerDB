//DECLARAR UNA VARIABLE EN C# 
// TIPO DE DATO + NOMBRE DE LA VARIABLE = VALOR
//int edad = 30;

//DECLARACION DE UNA CONSTANTE DE VARIABLES

int a = 10, b = 20;

Console.WriteLine(" ======== HOLA ESTA ES UNA PRUEBA DE OPERADORES BASICOS ========");
Console.WriteLine("SUMA: " + (a + b));
Console.WriteLine($"SUMA :{a} + {b} ={a + b}");
Console.WriteLine($"RESTA: {a}-{b}={a - b}");
Console.WriteLine($"MULTIPLICACION: {a}*{b}={a * b}");
Console.WriteLine($"DIVISION: {a}/{b}={a / b}");
Console.WriteLine($"MODULO: {a}%{b}={a % b}");
Console.WriteLine("============FIN DE OPERACIONES BASICAS=========");

//OPERADORES CONDICIONALES

Console.WriteLine("OPERADORES CONDICIONALES===============");
Console.WriteLine($"a == b: {a == b}"); //FALSE
Console.WriteLine($"a != b: {a != b}"); //TRUE
Console.WriteLine($"a > b: {a > b}"); //FALSE
Console.WriteLine("FIN DE CONDICIONALES==================");

//OPERADORES LOGICOS

Console.WriteLine("OPERADORES LOGICOS===============");
bool TieneLicencia = false;
bool esMayorEdad = true;

Console.WriteLine($" OPERADOR AND: {TieneLicencia && esMayorEdad}"); //TRUE SI CAMBIAMOS EL VALOR DE LA VARIABLE A FALSE EL RESULTADO SERA FALSE
Console.WriteLine($"OPERADOR OR: {TieneLicencia || esMayorEdad}"); //TRUE SI CAMBIAMOS EL VALOR DE LA VARIABLE A FALSE EL RESULTADO SERA TRUE
Console.WriteLine($" OPERADOR NOT: {!TieneLicencia}"); //FALSE SI CAMBIAMOS EL VALOR DE LA VARIABLE A FALSE EL RESULTADO SERA TRUE


Console.WriteLine("FIN DE OPERADORES LOGICOS    ==================");

Console.WriteLine("SWITCH   ===============");

String[] dias = { "LUNES", "MARTES", "MIERCOLES", "JUEVES", "VIERNES", "SABADO", "DOMINGO" };


Console.WriteLine("COMO TE LLAMAS?");
String nombre = Console.ReadLine();
Console.WriteLine("ESCOGE UN DIA DE LA SEMANA");
for (int i = 0; i < dias.Length; i++)
{
    Console.WriteLine($"DIA {i + 1} : {dias[i]}");
}
Console.WriteLine("INGRESA EL NUMERO DEL DIA DE LA SEMANA");
int dia = Convert.ToInt32(Console.ReadLine());

switch (dia)
{

    case 1:
        Console.WriteLine($"Hola {nombre} vaya {dias[dia - 1]} tan agotador");
        break;
    case 2:
        Console.WriteLine($"Hola {nombre} vaya {dias[dia - 1]}");
        break;
    case 3:
        Console.WriteLine($"Hola {nombre} vaya {dias[dia - 1]} tan productivo");
        break;
    case 4:
        Console.WriteLine($"Hola {nombre} vaya {dias[dia - 1]} de palomitas");
        break;
    case 5:
        Console.WriteLine($"Hola {nombre} vaya {dias[dia - 1]} de parranda");
        break;
    case 6:
        Console.WriteLine($"Hola {nombre} vaya {dias[dia - 1]} de estar en casa");
        break;
    case 7:
        Console.WriteLine($"Hola {nombre} vaya {dias[dia - 1]} tan relajante");
        break;

}
