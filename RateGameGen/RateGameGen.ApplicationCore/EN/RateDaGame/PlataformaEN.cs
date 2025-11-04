
using System;
// Definición clase PlataformaEN
namespace RateGameGen.ApplicationCore.EN.RateDaGame
{
public partial class PlataformaEN
{
/**
 *	Atributo id
 */
private int id;



/**
 *	Atributo nombre
 */
private string nombre;



/**
 *	Atributo juego
 */
private System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN> juego;






public virtual int Id {
        get { return id; } set { id = value;  }
}



public virtual string Nombre {
        get { return nombre; } set { nombre = value;  }
}



public virtual System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN> Juego {
        get { return juego; } set { juego = value;  }
}





public PlataformaEN()
{
        juego = new System.Collections.Generic.List<RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN>();
}



public PlataformaEN(int id, string nombre, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN> juego
                    )
{
        this.init (Id, nombre, juego);
}


public PlataformaEN(PlataformaEN plataforma)
{
        this.init (plataforma.Id, plataforma.Nombre, plataforma.Juego);
}

private void init (int id
                   , string nombre, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN> juego)
{
        this.Id = id;


        this.Nombre = nombre;

        this.Juego = juego;
}

public override bool Equals (object obj)
{
        if (obj == null)
                return false;
        PlataformaEN t = obj as PlataformaEN;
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
