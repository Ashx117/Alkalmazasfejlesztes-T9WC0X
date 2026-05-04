using MovieService.Models;

namespace MovieService.Data;

/// <summary>36 demo film — induláskor betöltve, ha a movies gyűjtemény üres.</summary>
public static class MovieSeed
{
    public static IReadOnlyList<Movie> DemoMovies { get; } =
    [
        M("Mátrix", 1999, "Sci-Fi", "Wachowski testvérek", "Neo felfedezi, hogy a valóság egy szimuláció."),
        M("Mátrix újratöltve", 2003, "Sci-Fi", "Wachowski testvérek", "Zion védelme és Neo választása."),
        M("Mátrix forradalmak", 2003, "Sci-Fi", "Wachowski testvérek", "Az emberiség utolsó esélye a gépek ellen."),
        M("Eredet", 2010, "Sci-Fi", "Christopher Nolan", "Álomba ágyazott lopás és egy utolsó küldetés."),
        M("Interstellar", 2014, "Sci-Fi", "Christopher Nolan", "Utazás egy új otthon kereséséért a csillagok között."),
        M("A sötét lovag", 2008, "Akció", "Christopher Nolan", "Batman szembesül a Kártyavárossal."),
        M("Ponyvaregény", 1994, "Krimi", "Quentin Tarantino", "Összefonódó történetek Los Angelesben."),
        M("Bárányok hallgatnak", 1991, "Thriller", "Jonathan Demme", "Egy FBI újonc és Hannibal Lecter."),
        M("Forrest Gump", 1994, "Dráma", "Robert Zemeckis", "Egy egyszerű ember kalandjai Amerika történelmében."),
        M("A keresztapa", 1972, "Krimi", "Francis Ford Coppola", "A Corleone család története."),
        M("A gyűrűk ura: A gyűrű szövetsége", 2001, "Fantasy", "Peter Jackson", "Frodo útja Mordor felé kezdetét veszi."),
        M("A gyűrűk ura: A két torony", 2002, "Fantasy", "Peter Jackson", "A középfölde háborúja mélyül."),
        M("A gyűrűk ura: A király visszatér", 2003, "Fantasy", "Peter Jackson", "A végső csata és a gyűrű sorsa."),
        M("Csillagok háborúja", 1977, "Sci-Fi", "George Lucas", "Luke Skywalker és a lázadók első győzelmei."),
        M("A Birodalom visszavág", 1980, "Sci-Fi", "Irvin Kershner", "Luke Jedi-tanulmányai és Vader titka."),
        M("A jedi visszatér", 1983, "Sci-Fi", "Richard Marquand", "A Halálcsillag újjáépül és a végső ütközet."),
        M("Blade Runner", 1982, "Sci-Fi", "Ridley Scott", "Replikánsok és egy magányos blade runner."),
        M("Szárnyas fejvadász 2049", 2017, "Sci-Fi", "Denis Villeneuve", "K új felfedezése a jövő Los Angelesében."),
        M("Dűne", 2021, "Sci-Fi", "Denis Villeneuve", "Paul Atreides és az Arrakis sorsa."),
        M("Dűne: Második rész", 2024, "Sci-Fi", "Denis Villeneuve", "A fremenekkel szövetkezve Paul háborút indít."),
        M("Alien – A nyolcadik utas: a halál", 1979, "Horror", "Ridley Scott", "Legénység idegen lényvel találkozik."),
        M("Gladiátor", 2000, "Akció", "Ridley Scott", "Rabszolgából gladiátor Rómában."),
        M("A nagy dobás", 2015, "Dráma", "Adam McKay", "A 2008-as pénzügyi válság háttere."),
        M("Whiplash", 2014, "Dráma", "Damien Chazelle", "Egy dobos és a könyörtelen tanár."),
        M("Érkezés", 2016, "Sci-Fi", "Denis Villeneuve", "Nyelvész és idegen lények kommunikációja."),
        M("Get Out", 2017, "Horror", "Jordan Peele", "Egy fiatal férfi rémisztő hétvégéje."),
        M("Parasite", 2019, "Thriller", "Bong Joon-ho", "Két család élete összefonódik Szöulban."),
        M("1917", 2019, "Háborús", "Sam Mendes", "Egyetlen snitt hatású első világháborús küldetés."),
        M("Top Gun: Maverick", 2022, "Akció", "Joseph Kosinski", "Pete Mitchell visszatér a pilótaképzéshez."),
        M("Oppenheimer", 2023, "Dráma", "Christopher Nolan", "Az atombomba megalkotójának élete."),
        M("Barbie", 2023, "Vígjáték", "Greta Gerwig", "Barbie felfedezi a való világot."),
        M("Spirited Away", 2001, "Animáció", "Miyazaki Hayao", "Chihiro a szellemek világában."),
        M("A hetedik", 1995, "Thriller", "David Fincher", "Két nyomozó és a hét főbűn."),
        M("Harcosok klubja", 1999, "Dráma", "David Fincher", "Egy alvászavaros férfi és Tyler Durden."),
        M("A remény rabjai", 1994, "Dráma", "Frank Darabont", "Andy Dufresne és a Shawshank börtön."),
        M("Casablanca", 1942, "Romantika", "Michael Curtiz", "Rick és Ilsa története a második világháborúban.")
    ];

    private static Movie M(string title, int year, string genre, string director, string description) =>
        new()
        {
            Title = title,
            Year = year,
            Genre = genre,
            Director = director,
            Description = description,
            PosterUrl = null
        };
}
