using System;
using System.IO;
using System.Collections.Generic;

class Vacuna
{
    public string nombre;
    public string fecha;

    public Vacuna(string nombre, string fecha)
    {
        this.nombre = nombre;
        this.fecha = fecha;
    }
}

class Persona
{
    public string cui;
    public List<Vacuna> vacunas;

    public Persona(string cui)
    {
        this.cui = cui;
        vacunas = new List<Vacuna>();
    }
}

class TablaHash
{
    private Persona[] tabla;
    private int tamanio;

    public TablaHash(int tamanio)
    {
        this.tamanio = tamanio;
        tabla = new Persona[tamanio];
    }

    private int obtenerIndice(string cui)
    {
        long num = long.Parse(cui);
        return (int)(num % tamanio);
    }

    public void insertar(Persona persona)
    {
        int indice = obtenerIndice(persona.cui);
        int inicio = indice;

        while (tabla[indice] != null && tabla[indice].cui != persona.cui)
        {
            indice = (indice + 1) % tamanio;
            if (indice == inicio)
            {
                Console.WriteLine("Tabla llena");
                return;
            }
        }
        tabla[indice] = persona;
    }

    public Persona buscar(string cui)
    {
        int indice = obtenerIndice(cui);
        int inicio = indice;

        while (tabla[indice] != null)
        {
            if (tabla[indice].cui == cui)
                return tabla[indice];

            indice = (indice + 1) % tamanio;
            if (indice == inicio)
                break;
        }
        return null;
    }

    public Persona[] obtenerTodos()
    {
        return tabla;
    }
}

class Programa
{
    static string archivo = "vacunas.txt";
    static TablaHash tablaHash = new TablaHash(100);

    static void Main()
    {
        cargarArchivo();

        while (true)
        {
            Console.WriteLine("\n=== REGISTRO DE VACUNAS ===");
            Console.WriteLine("1. Buscar persona por CUI");
            Console.WriteLine("2. Registrar vacuna");
            Console.WriteLine("3. Registrar nueva persona");
            Console.WriteLine("4. Salir");
            Console.Write("Opcion: ");

            string opcion = Console.ReadLine();

            if (opcion == "1")
                buscarPersona();
            else if (opcion == "2")
                registrarVacuna();
            else if (opcion == "3")
                registrarPersona();
            else if (opcion == "4")
                break;
            else
                Console.WriteLine("Opcion invalida");
        }
    }

    static void buscarPersona()
    {
        Console.Write("Ingrese CUI: ");
        string cui = Console.ReadLine();

        Persona persona = tablaHash.buscar(cui);
        if (persona == null)
        {
            Console.WriteLine("La persona con CUI " + cui + " no existe en el registro.");
        }
        else
        {
            Console.WriteLine("Vacunas de la persona con CUI: " + cui);
            if (persona.vacunas.Count == 0)
            {
                Console.WriteLine("No tiene vacunas registradas.");
            }
            else
            {
                foreach (Vacuna v in persona.vacunas)
                {
                    Console.WriteLine("  - " + v.nombre + " | Fecha: " + v.fecha);
                }
            }
        }
    }

    static void registrarPersona()
    {
        Console.Write("Ingrese CUI de la nueva persona: ");
        string cui = Console.ReadLine();

        Persona existente = tablaHash.buscar(cui);
        if (existente != null)
        {
            Console.WriteLine("La persona ya existe.");
            return;
        }

        Persona nueva = new Persona(cui);
        tablaHash.insertar(nueva);
        guardarArchivo();
        Console.WriteLine("Persona registrada.");
    }

    static void registrarVacuna()
    {
        Console.Write("Ingrese CUI: ");
        string cui = Console.ReadLine();

        Persona persona = tablaHash.buscar(cui);
        if (persona == null)
        {
            Console.WriteLine("La persona con CUI " + cui + " no existe en el registro.");
            return;
        }

        Console.Write("Nombre de la vacuna: ");
        string nombre = Console.ReadLine();
        Console.Write("Fecha (dd/MM/yyyy): ");
        string fecha = Console.ReadLine();

        persona.vacunas.Add(new Vacuna(nombre, fecha));
        guardarArchivo();
        Console.WriteLine("Vacuna registrada.");
    }

    static void cargarArchivo()
    {
        if (!File.Exists(archivo))
            return;

        string[] lineas = File.ReadAllLines(archivo);
        foreach (string linea in lineas)
        {
            if (string.IsNullOrWhiteSpace(linea)) continue;

            int separador = linea.IndexOf(':');
            if (separador == -1) continue;

            string cui = linea.Substring(0, separador);
            string jsonVacunas = linea.Substring(separador + 1);

            Persona persona = new Persona(cui);

            jsonVacunas = jsonVacunas.Trim('[', ']');
            if (!string.IsNullOrWhiteSpace(jsonVacunas))
            {
                string[] objetos = jsonVacunas.Split(new string[] { "},{" }, StringSplitOptions.None);
                foreach (string obj in objetos)
                {
                    string limpio = obj.Trim('{', '}');
                    string nombreVacuna = "";
                    string fechaVacuna = "";

                    string[] partes = limpio.Split(',');
                    foreach (string parte in partes)
                    {
                        string[] kv = parte.Split(':');
                        if (kv.Length < 2) continue;
                        string clave = kv[0].Trim('"', ' ');
                        string valor = kv[1].Trim('"', ' ');

                        if (clave == "vacuna") nombreVacuna = valor;
                        else if (clave == "fecha") fechaVacuna = valor;
                    }

                    if (!string.IsNullOrEmpty(nombreVacuna))
                        persona.vacunas.Add(new Vacuna(nombreVacuna, fechaVacuna));
                }
            }

            tablaHash.insertar(persona);
        }
    }

    static void guardarArchivo()
    {
        List<string> lineas = new List<string>();

        foreach (Persona persona in tablaHash.obtenerTodos())
        {
            if (persona == null) continue;

            string linea = persona.cui + ":[";
            List<string> vacunaJson = new List<string>();

            foreach (Vacuna v in persona.vacunas)
            {
                vacunaJson.Add("{\"vacuna\":\"" + v.nombre + "\",\"fecha\":\"" + v.fecha + "\"}");
            }

            linea += string.Join(",", vacunaJson) + "]";
            lineas.Add(linea);
        }

        File.WriteAllLines(archivo, lineas);
    }
}
