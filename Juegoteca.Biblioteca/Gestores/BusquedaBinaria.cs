using Juegoteca.Biblioteca.Modelos;

public int BusquedaBinaria(List<Videojuego> JuegosDisponibles, string titulo)
{
    if (JuegosDisponibles == null || JuegosDisponibles.Count == 0 || string.IsNullOrWhiteSpace(titulo))
    {
        return -1;
    }

    int n = JuegosDisponibles.Count;
    var juegosOrdenados = new List<Videojuego>(n);
    var indicesOriginales = new List<int>(n);

    // Copiar elementos y conservar sus índices originales
    for (int i = 0; i < n; i++)
    {
        juegosOrdenados.Add(JuegosDisponibles[i]);
        indicesOriginales.Add(i);
    }

    // Ordenamiento manual (Bubble Sort) sin OrderBy
    for (int i = 0; i < n - 1; i++)
    {
        for (int j = 0; j < n - 1 - i; j++)
        {
            if (string.Compare(juegosOrdenados[j].Titulo, juegosOrdenados[j + 1].Titulo, StringComparison.OrdinalIgnoreCase) > 0)
            {
                var tempJuego = juegosOrdenados[j];
                juegosOrdenados[j] = juegosOrdenados[j + 1];
                juegosOrdenados[j + 1] = tempJuego;

                int tempIdx = indicesOriginales[j];
                indicesOriginales[j] = indicesOriginales[j + 1];
                indicesOriginales[j + 1] = tempIdx;
            }
        }
    }

    // Búsqueda binaria sobre la lista ya ordenada
    int izq = 0;
    int der = n - 1;

    while (izq <= der)
    {
        int medio = izq + (der - izq) / 2;
        int comparacion = string.Compare(juegosOrdenados[medio].Titulo, titulo, StringComparison.OrdinalIgnoreCase);

        if (comparacion == 0)
        {
            return indicesOriginales[medio];
        }
        if (comparacion < 0)
        {
            izq = medio + 1;
        }
        else
        {
            der = medio - 1;
        }
    }

    return -1;
}