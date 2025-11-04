
using System;
// Definición clase ValoracionEN
namespace RateGameGen.ApplicationCore.EN.RateDaGame
{
public partial class ValoracionEN
{
/**
 *	Atributo id
 */
private int id;



/**
 *	Atributo puntuacion
 */
private System.Collections.Generic.IList<int> puntuacion;



/**
 *	Atributo resenya
 */
private string resenya;



/**
 *	Atributo usuario
 */
private RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN usuario;



/**
 *	Atributo juego
 */
private RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN juego;



/**
 *	Atributo notificacion
 */
private RateGameGen.ApplicationCore.EN.RateDaGame.NotificacionEN notificacion;






public virtual int Id {
        get { return id; } set { id = value;  }
}



public virtual System.Collections.Generic.IList<int> Puntuacion {
        get { return puntuacion; } set { puntuacion = value;  }
}



public virtual string Resenya {
        get { return resenya; } set { resenya = value;  }
}



public virtual RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN Usuario {
        get { return usuario; } set { usuario = value;  }
}



public virtual RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN Juego {
        get { return juego; } set { juego = value;  }
}



public virtual RateGameGen.ApplicationCore.EN.RateDaGame.NotificacionEN Notificacion {
        get { return notificacion; } set { notificacion = value;  }
}





public ValoracionEN()
{
}



public ValoracionEN(int id, System.Collections.Generic.IList<int> puntuacion, string resenya, RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN usuario, RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN juego, RateGameGen.ApplicationCore.EN.RateDaGame.NotificacionEN notificacion
                    )
{
        this.init (Id, puntuacion, resenya, usuario, juego, notificacion);
}


public ValoracionEN(ValoracionEN valoracion)
{
        this.init (valoracion.Id, valoracion.Puntuacion, valoracion.Resenya, valoracion.Usuario, valoracion.Juego, valoracion.Notificacion);
}

private void init (int id
                   , System.Collections.Generic.IList<int> puntuacion, string resenya, RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN usuario, RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN juego, RateGameGen.ApplicationCore.EN.RateDaGame.NotificacionEN notificacion)
{
        this.Id = id;


        this.Puntuacion = puntuacion;

        this.Resenya = resenya;

        this.Usuario = usuario;

        this.Juego = juego;

        this.Notificacion = notificacion;
}

public override bool Equals (object obj)
{
        if (obj == null)
                return false;
        ValoracionEN t = obj as ValoracionEN;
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
