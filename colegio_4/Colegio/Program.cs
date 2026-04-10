#nullable disable
using System;

class Program
{
    static void Main()
    {
        ListaEstudiantes lista = new ListaEstudiantes();
        int opcion;

        do
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1. Agregar estudiante");
            Console.WriteLine("2. Listar estudiantes");
            Console.WriteLine("3. Buscar estudiante");
            Console.WriteLine("4. Eliminar estudiante");
            Console.WriteLine("5. Gestionar materias");
            Console.WriteLine("0. Salir");
            Console.Write("Opción: ");

            opcion = int.Parse(Console.ReadLine() ?? "0");

            switch (opcion)
            {
                case 1:
                    Console.Write("Nombre: ");
                    string n = Console.ReadLine() ?? "";

                    Console.Write("Apellido: ");
                    string a = Console.ReadLine() ?? "";

                    Console.Write("Dirección: ");
                    string d = Console.ReadLine() ?? "";

                    Console.Write("Celular: ");
                    string c = Console.ReadLine() ?? "";

                    Console.Write("Email: ");
                    string e = Console.ReadLine() ?? "";

                    lista.Agregar(n, a, d, c, e);
                    break;

                case 2:
                    lista.Listar();
                    break;

                case 3:
                    Console.Write("Código: ");
                    int cod = int.Parse(Console.ReadLine() ?? "0");

                    var est = lista.Buscar(cod);

                    if (est != null)
                        Console.WriteLine($"Encontrado: {est.dato.nombre} {est.dato.apellido}");
                    else
                        Console.WriteLine("No encontrado");
                    break;

                case 4:
                    Console.Write("Código: ");
                    int codE = int.Parse(Console.ReadLine() ?? "0");
                    lista.Eliminar(codE);
                    break;

                case 5:
                    GestionMaterias(lista);
                    break;
            }

        } while (opcion != 0);
    }

    static void GestionMaterias(ListaEstudiantes lista)
    {
        Console.Write("Código estudiante: ");
        int cod = int.Parse(Console.ReadLine() ?? "0");

        var est = lista.Buscar(cod);

        if (est == null)
        {
            Console.WriteLine("Estudiante no encontrado");
            return;
        }

        int op;

        do
        {
            Console.WriteLine("\n--- MATERIAS ---");
            Console.WriteLine("1. Agregar materia");
            Console.WriteLine("2. Listar materias");
            Console.WriteLine("3. Modificar nota");
            Console.WriteLine("4. Eliminar materia");
            Console.WriteLine("0. Volver");
            Console.Write("Opción: ");

            op = int.Parse(Console.ReadLine() ?? "0");

            switch (op)
            {
                case 1:
                    Console.Write("Materia: ");
                    string m = Console.ReadLine() ?? "";

                    Console.Write("Nota: ");
                    double n = double.Parse(Console.ReadLine() ?? "0");

                    est.dato.materias.Agregar(m, n);
                    break;

                case 2:
                    est.dato.materias.Listar();
                    break;

                case 3:
                    Console.Write("Materia: ");
                    string mm = Console.ReadLine() ?? "";

                    Console.Write("Nueva nota: ");
                    double nn = double.Parse(Console.ReadLine() ?? "0");

                    est.dato.materias.Modificar(mm, nn);
                    break;

                case 4:
                    Console.Write("Materia: ");
                    string del = Console.ReadLine() ?? "";

                    est.dato.materias.Eliminar(del);
                    break;
            }

        } while (op != 0);
    }
}

// ===================== ESTUDIANTE =====================
class Estudiante
{
    public int codigo;
    public string nombre;
    public string apellido;
    public string direccion;
    public string celular;
    public string email;

    public ListaMaterias materias;

    public Estudiante(int codigo, string nombre, string apellido,string direccion, string celular, string email)
    {
        this.codigo = codigo;
        this.nombre = nombre;
        this.apellido = apellido;
        this.direccion = direccion;
        this.celular = celular;
        this.email = email;

        materias = new ListaMaterias();
    }
}

// ===================== NODO ESTUDIANTE =====================
class NodoEstudiante
{
    public Estudiante dato;
    public NodoEstudiante siguiente;

    public NodoEstudiante(Estudiante dato)
    {
        this.dato = dato;
        this.siguiente = null;
    }
}

// ===================== LISTA ESTUDIANTES =====================
class ListaEstudiantes
{
    public NodoEstudiante cabeza;
    int contador = 1;

    public void Agregar(string nombre, string apellido, string direccion, string celular, string email)
    {
        Estudiante e = new Estudiante(contador++, nombre, apellido, direccion, celular, email);
        NodoEstudiante nuevo = new NodoEstudiante(e);

        if (cabeza == null)
            cabeza = nuevo;
        else
        {
            NodoEstudiante aux = cabeza;
            while (aux.siguiente != null)
                aux = aux.siguiente;

            aux.siguiente = nuevo;
        }
    }

    public void Listar()
    {
        NodoEstudiante aux = cabeza;

        if (aux == null)
        {
            Console.WriteLine("No hay estudiantes");
            return;
        }

        while (aux != null)
        {
            Console.WriteLine($"{aux.dato.codigo} - {aux.dato.nombre} {aux.dato.apellido}");
            aux = aux.siguiente;
        }
    }

    public NodoEstudiante Buscar(int codigo)
    {
        NodoEstudiante aux = cabeza;

        while (aux != null)
        {
            if (aux.dato.codigo == codigo)
                return aux;

            aux = aux.siguiente;
        }

        return null;
    }

    public void Eliminar(int codigo)
    {
        if (cabeza == null) return;

        if (cabeza.dato.codigo == codigo)
        {
            cabeza = cabeza.siguiente;
            return;
        }

        NodoEstudiante aux = cabeza;

        while (aux.siguiente != null && aux.siguiente.dato.codigo != codigo)
            aux = aux.siguiente;

        if (aux.siguiente != null)
            aux.siguiente = aux.siguiente.siguiente;
    }
}

// ===================== MATERIAS =====================
class Materia
{
    public string nombre;
    public double nota;

    public Materia(string nombre, double nota)
    {
        this.nombre = nombre;
        this.nota = nota;
    }
}

class NodoMateria
{
    public Materia dato;
    public NodoMateria siguiente;

    public NodoMateria(Materia dato)
    {
        this.dato = dato;
        this.siguiente = null;
    }
}

class ListaMaterias
{
    NodoMateria cabeza;

    public void Agregar(string nombre, double nota)
    {
        if (Buscar(nombre) != null)
        {
            Console.WriteLine("La materia ya existe");
            return;
        }

        NodoMateria nuevo = new NodoMateria(new Materia(nombre, nota));

        if (cabeza == null)
            cabeza = nuevo;
        else
        {
            NodoMateria aux = cabeza;
            while (aux.siguiente != null)
                aux = aux.siguiente;

            aux.siguiente = nuevo;
        }
    }

    public void Listar()
    {
        NodoMateria aux = cabeza;

        if (aux == null)
        {
            Console.WriteLine("No hay materias");
            return;
        }

        while (aux != null)
        {
            Console.WriteLine($"{aux.dato.nombre} - {aux.dato.nota}");
            aux = aux.siguiente;
        }
    }

    public NodoMateria Buscar(string nombre)
    {
        NodoMateria aux = cabeza;

        while (aux != null)
        {
            if (aux.dato.nombre == nombre)
                return aux;

            aux = aux.siguiente;
        }

        return null;
    }

    public void Modificar(string nombre, double nota)
    {
        var m = Buscar(nombre);
        if (m != null)
            m.dato.nota = nota;
    }

    public void Eliminar(string nombre)
    {
        if (cabeza == null) return;

        if (cabeza.dato.nombre == nombre)
        {
            cabeza = cabeza.siguiente;
            return;
        }

        NodoMateria aux = cabeza;

        while (aux.siguiente != null && aux.siguiente.dato.nombre != nombre)
            aux = aux.siguiente;

        if (aux.siguiente != null)
            aux.siguiente = aux.siguiente.siguiente;
    }
}