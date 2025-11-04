
using System;
// Definición clase JuegoEN
namespace RateGameGen.ApplicationCore.EN.RateDaGame
{
public partial class JuegoEN
{
/**
 *	Atributo id
 */
private int id;



/**
 *	Atributo lista
 */
private System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.ListaEN> lista;



/**
 *	Atributo nombre
 */
private string nombre;



/**
 *	Atributo fecha_subida
 */
private Nullable<DateTime> fecha_subida;



/**
 *	Atributo punt_media
 */
private RateGameGen.ApplicationCore.Enumerated.RateDaGame.PuntuacionEnum punt_media;



/**
 *	Atributo valoracion
 */
private System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.ValoracionEN> valoracion;



/**
 *	Atributo plataforma
 */
private System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.PlataformaEN> plataforma;



/**
 *	Atributo genero
 */
private System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.GeneroEN> genero;






public virtual int Id {
        get { return id; } set { id = value;  }
}



public virtual System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.ListaEN> Lista {
        get { return lista; } set { lista = value;  }
}



public virtual string Nombre {
        get { return nombre; } set { nombre = value;  }
}



public virtual Nullable<DateTime> Fecha_subida {
        get { return fecha_subida; } set { fecha_subida = value;  }
}



public virtual RateGameGen.ApplicationCore.Enumerated.RateDaGame.PuntuacionEnum Punt_media {
        get { return punt_media; } set { punt_media = value;  }
}



public virtual System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.ValoracionEN> Valoracion {
        get { return valoracion; } set { valoracion = value;  }
}



public virtual System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.PlataformaEN> Plataforma {
        get { return plataforma; } set { plataforma = value;  }
}



public virtual System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.GeneroEN> Genero {
        get { return genero; } set { genero = value;  }
}





public JuegoEN()
{
        lista = new System.Collections.Generic.List<RateGameGen.ApplicationCore.EN.RateDaGame.ListaEN>();
        valoracion = new System.Collections.Generic.List<RateGameGen.ApplicationCore.EN.RateDaGame.ValoracionEN>();
        plataforma = new System.Collections.Generic.List<RateGameGen.ApplicationCore.EN.RateDaGame.PlataformaEN>();
        genero = new System.Collections.Generic.List<RateGameGen.ApplicationCore.EN.RateDaGame.GeneroEN>();
}



public JuegoEN(int id, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.ListaEN> lista, string nombre, Nullable<DateTime> fecha_subida, RateGameGen.ApplicationCore.Enumerated.RateDaGame.PuntuacionEnum punt_media, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.ValoracionEN> valoracion, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.PlataformaEN> plataforma, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.GeneroEN> genero
               )
{
        this.init (Id, lista, nombre, fecha_subida, punt_media, valoracion, plataforma, genero);
}


public JuegoEN(JuegoEN juego)
{
        this.init (juego.Id, juego.Lista, juego.Nombre, juego.Fecha_subida, juego.Punt_media, juego.Valoracion, juego.Plataforma, juego.Genero);
}

private void init (int id
                   , System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.ListaEN> lista, string nombre, Nullable<DateTime> fecha_subida, RateGameGen.ApplicationCore.Enumerated.RateDaGame.PuntuacionEnum punt_media, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.ValoracionEN> valoracion, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.PlataformaEN> plataforma, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.GeneroEN> genero)
{
        this.Id = id;


        this.Lista = lista;

        this.Nombre = nombre;

        this.Fecha_subida = fecha_subida;

        this.Punt_media = punt_media;

        this.Valoracion = valoracion;

        this.Plataforma = plataforma;

        this.Genero = genero;
}

public override bool Equals (object obj)
{
        if (obj == null)
                return false;
        JuegoEN t = obj as JuegoEN;
        if (t == null)
                return false;
        if (Id.Equals (t.Id))
                return true;
        else
                return false;
}

public override int GetHashCode ()
{
        int hash = 13;

        hash += this.Id.GetHashCode ();
        return hash;
}
}
}
