namespace BuscadorGuardiaCivilCac;

/// <summary>
/// Textos de la interfaz en español, inglés, euskera y asturiano (bable).
/// Los datos (denominaciones oficiales y cargos) permanecen en castellano.
/// Misma tabla que Idioma.java: las dos versiones se comportan igual.
/// </summary>
public sealed class Idioma
{
    private readonly Dictionary<string, string> _t;
    public string Codigo { get; }
    private Idioma(string codigo, Dictionary<string, string> t) { Codigo = codigo; _t = t; }
    public string Get(string clave) => _t.TryGetValue(clave, out var v) ? v : clave;

    public static Idioma De(string? codigo) => codigo?.ToLowerInvariant() switch
    {
        "en" or "english" => new Idioma("en", En),
        "eu" or "euskera" or "basque" => new Idioma("eu", Eu),
        "ast" or "bable" or "asturiano" or "asturian" => new Idioma("ast", Ast),
        _ => new Idioma("es", Es),
    };

    private static readonly Dictionary<string, string> Es = new()
    {
        ["titulo"] = "Páginas Amarillas de la Guardia Civil de Cáceres",
        ["fuente"] = "Fuentes: directorio oficial de unidades de la Guardia Civil (https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/COMPANIA-DE-CACERES/) y portal oficial (web.guardiacivil.es / sede.guardiacivil.gob.es) (consultado 2026-12-10). Comprueba siempre el dato en la fuente antes de usarlo.",
        ["resultados"] = "resultados",
        ["sinResultados"] = "Sin resultados para esa búsqueda. Prueba con menos palabras o con --listar.",
        ["prompt"] = "buscar> ",
        ["ayudaInter"] = "Escribe un término (ej: justo, trafico, armas, 062), 'listar', 'servicios', 'personas', 'ayuda' o 'salir'.",
        ["exportado"] = "Exportado a",
        ["cargados"] = "contactos cargados",
        ["uso"] = """
            Uso:
              BuscadorGuardiaCivilCac.exe [--idioma es|en|eu|ast] [--datos ruta\contactos.csv]
              BuscadorGuardiaCivilCac.exe --listar [--tipo servicio|persona]
              BuscadorGuardiaCivilCac.exe --buscar <texto...> [--tipo servicio|persona]
              BuscadorGuardiaCivilCac.exe --exportar <fichero.csv> [consulta...]
              BuscadorGuardiaCivilCac.exe --pruebas     (pruebas automáticas)
              BuscadorGuardiaCivilCac.exe --ayuda
            Sin argumentos arranca el modo interactivo. La búsqueda ignora
            acentos y mayúsculas: «caceres» encuentra a «Cáceres» y
            «trafico» encuentra a «Tráfico».
            """,
    };

    private static readonly Dictionary<string, string> En = new()
    {
        ["titulo"] = "Yellow Pages of the Guardia Civil of Cáceres",
        ["fuente"] = "Sources: the official Guardia Civil units directory (https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/COMPANIA-DE-CACERES/) and official portal (web.guardiacivil.es / sede.guardiacivil.gob.es) (checked 2026-12-10). Always verify the data at the source before use.",
        ["resultados"] = "results",
        ["sinResultados"] = "No results for that search. Try fewer words or --listar.",
        ["prompt"] = "search> ",
        ["ayudaInter"] = "Type a term (e.g. justo, trafico, armas, 062), 'listar', 'servicios', 'personas', 'ayuda' or 'salir'.",
        ["exportado"] = "Exported to",
        ["cargados"] = "contacts loaded",
        ["uso"] = """
            Usage:
              BuscadorGuardiaCivilCac.exe [--idioma es|en|eu|ast] [--datos path\contactos.csv]
              BuscadorGuardiaCivilCac.exe --listar [--tipo servicio|persona]
              BuscadorGuardiaCivilCac.exe --buscar <text...> [--tipo servicio|persona]
              BuscadorGuardiaCivilCac.exe --exportar <file.csv> [query...]
              BuscadorGuardiaCivilCac.exe --pruebas     (automated tests)
              BuscadorGuardiaCivilCac.exe --ayuda
            With no arguments it starts interactive mode. Search ignores
            accents and case: "caceres" finds "Cáceres" and
            "trafico" finds "Tráfico".
            """,
    };

    private static readonly Dictionary<string, string> Eu = new()
    {
        ["titulo"] = "Cáceresko Guardia Zibilaren Orri Horiak",
        ["fuente"] = "Iturriak: Guardia Zibilaren unitateen direktorio ofiziala (https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/COMPANIA-DE-CACERES/) eta ataria ofiziala (web.guardiacivil.es / sede.guardiacivil.gob.es) (2026-12-10ean kontsultatuta). Erabili aurretik beti egiaztatu datua iturrian.",
        ["resultados"] = "emaitza",
        ["sinResultados"] = "Ez dago emaitzarik bilaketa horretarako. Saiatu hitz gutxiagorekin edo --listar aukerarekin.",
        ["prompt"] = "bilatu> ",
        ["ayudaInter"] = "Idatzi termino bat (adib. justo, trafico, armas, 062), 'listar', 'servicios', 'personas', 'ayuda' edo 'salir'.",
        ["exportado"] = "Esportatua hona",
        ["cargados"] = "kontaktu kargatuak",
        ["uso"] = """
            Erabilera:
              BuscadorGuardiaCivilCac.exe [--idioma es|en|eu|ast] [--datos bidea\contactos.csv]
              BuscadorGuardiaCivilCac.exe --listar [--tipo servicio|persona]
              BuscadorGuardiaCivilCac.exe --buscar <testua...> [--tipo servicio|persona]
              BuscadorGuardiaCivilCac.exe --exportar <fitxategia.csv> [kontsulta...]
              BuscadorGuardiaCivilCac.exe --pruebas     (proba automatikoak)
              BuscadorGuardiaCivilCac.exe --ayuda
            Argumenturik gabe modu interaktiboa irekitzen da. Bilaketak
            azentuak eta maiuskulak alde batera uzten ditu: «caceres»
            hitzak «Cáceres» aurkitzen du.
            """,
    };

    private static readonly Dictionary<string, string> Ast = new()
    {
        ["titulo"] = "Páxines Marielles de la Guardia Civil de Cáceres",
        ["fuente"] = "Fontes: direutoriu oficial d'unidaes de la Guardia Civil (https://web.guardiacivil.es/es/colaboracion/atencionciudadano_1/directorio-de-telefonos-y-direcciones/COMPANIA-DE-CACERES/) y portal oficial (web.guardiacivil.es / sede.guardiacivil.gob.es) (consultáu'l 2026-12-10). Comprueba siempre'l datu na fonte enantes d'usalu.",
        ["resultados"] = "resultaos",
        ["sinResultados"] = "Ensin resultaos pa esa busqueda. Prueba con menos pallabres o con --listar.",
        ["prompt"] = "buscar> ",
        ["ayudaInter"] = "Escribi un términu (ex: justo, trafico, armas, 062), 'listar', 'servicios', 'personas', 'ayuda' o 'salir'.",
        ["exportado"] = "Exportáu a",
        ["cargados"] = "contactos cargaos",
        ["uso"] = """
            Usu:
              BuscadorGuardiaCivilCac.exe [--idioma es|en|eu|ast] [--datos ruta\contactos.csv]
              BuscadorGuardiaCivilCac.exe --listar [--tipo servicio|persona]
              BuscadorGuardiaCivilCac.exe --buscar <testu...> [--tipo servicio|persona]
              BuscadorGuardiaCivilCac.exe --exportar <ficheru.csv> [consulta...]
              BuscadorGuardiaCivilCac.exe --pruebas     (pruebes automátiques)
              BuscadorGuardiaCivilCac.exe --ayuda
            Ensin argumentos arranca'l mou interactivu. La busqueda
            ignora acentos y mayuscules: «caceres» atopa a «Cáceres».
            """,
    };
}
