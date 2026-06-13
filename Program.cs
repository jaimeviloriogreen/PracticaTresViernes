// Clase base
class Persona(string nombre, string apellido, int edad) {
  // Propiedaes -> Manipulan datos
  public string Nombre { get; set; } = nombre;
  public string Apellido { get; set; } = apellido;
  public int Edad { get; set; } = edad;

  // Método constructor convencional
  // public Persona(string nombre, string apellido, int edad) {
  //   Nombre = nombre;
  //   Apellido = apellido;
  //   Edad = edad;
  // }

  // Métodos -> Realizan acciones (Comportamiento)
  public void Hablar() {
    Console.WriteLine($"{Nombre} {Apellido} está hablando.");
  }
  public void Caminar() {
    Console.WriteLine($"{Nombre} {Apellido} está caminando.");
  }
  public int IndicarEdad() {
    return Edad;
  }
  public bool VerificarEdad(int edadAVerificar) {
    return Edad >= edadAVerificar;
  }

  public bool VerificarRangoEdad(int edadInicio, int edadFin) {
    return Edad >= edadInicio && Edad <= edadFin; // Verdadero si se cumple ambas condiciones
  }
}

class Estudiante(string nombre, string apellido, int edad, string matricula) : Persona(nombre, apellido, edad) {

  public string Matricula { get; set; } = matricula;

  public void RecorrerAsignturas(List<string> asignaturas) {
    Console.WriteLine($"{Nombre} está cursando: \n");
    int i = 1;
    asignaturas.ForEach(asignatura => {
      Console.WriteLine($"{i} - {asignatura}");

      i += 1;
    });
  }

}


class Program {
  static void Main(string[] args) {
    // Instancia de mi clase
    // Persona fernando = new("Fernando", "Gerez", 22);
    // fernando.Caminar();
    // fernando.Hablar();
    // int edad = fernando.IndicarEdad();
    // Console.WriteLine($"La edad de {fernando.Nombre} es {edad}");

    // Persona wandel = new("Wandel", "Mejía", 22);

    // bool esMayorDeEdad = wandel.VerificarEdad(18);
    // bool seEncuentraEnRango = wandel.VerificarRangoEdad(18, 30);
    // Console.WriteLine(seEncuentraEnRango);

    Estudiante nelson = new("Nelson", "Frías", 21, "LR-2023-02-1233");
    nelson.Caminar();
    nelson.Hablar();
    int edad = nelson.IndicarEdad();
    Console.WriteLine(nelson.Matricula);

    nelson.RecorrerAsignturas(["Lenguaje de programación II", "Física I", "Base de Datos I"]);
  }
}