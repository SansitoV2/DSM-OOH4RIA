
using System;
// Definición clase ListaEN
namespace RateGameGen.ApplicationCore.EN.RateDaGame
{
public partial class ListaEN
{
/**
 *	Atributo id
 */
private int id;



/**
 *	Atributo usuario
 */
private RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN usuario;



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



public virtual RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN Usuario {
        get { return usuario; } set { usuario = value;  }
}



public virtual string Nombre {
        get { return nombre; } set { nombre = value;  }
}



public virtual System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN> Juego {
        get { return juego; } set { juego = value;  }
}





public ListaEN()
{
        juego = new System.Collections.Generic.List<RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN>();
}



public ListaEN(int id, RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN usuario, string nombre, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN> juego
               )
{
        this.init (Id, usuario, nombre, juego);
}


public ListaEN(ListaEN lista)
{
        this.init (lista.Id, lista.Usuario, lista.Nombre, lista.Juego);
}

private void init (int id
                   , RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN usuario, string nombre, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN> juego)
{
        this.Id = id;


        this.Usuario = usuario;

        this.Nombre = nombre;

        this.Juego = juego;
}

public override bool Equals (object obj)
{
        if (obj == null)
                return false;
        ListaEN t = obj as ListaEN;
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
