
using System;
// Definición clase NotificacionEN
namespace RateGameGen.ApplicationCore.EN.RateDaGame
{
public partial class NotificacionEN
{
/**
 *	Atributo mensaje
 */
private string mensaje;



/**
 *	Atributo id
 */
private int id;



/**
 *	Atributo valoracion
 */
private RateGameGen.ApplicationCore.EN.RateDaGame.ValoracionEN valoracion;



/**
 *	Atributo usuario
 */
private RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN usuario;






public virtual string Mensaje {
        get { return mensaje; } set { mensaje = value;  }
}



public virtual int Id {
        get { return id; } set { id = value;  }
}



public virtual RateGameGen.ApplicationCore.EN.RateDaGame.ValoracionEN Valoracion {
        get { return valoracion; } set { valoracion = value;  }
}



public virtual RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN Usuario {
        get { return usuario; } set { usuario = value;  }
}





public NotificacionEN()
{
}



public NotificacionEN(int id, string mensaje, RateGameGen.ApplicationCore.EN.RateDaGame.ValoracionEN valoracion, RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN usuario
                      )
{
        this.init (Id, mensaje, valoracion, usuario);
}


public NotificacionEN(NotificacionEN notificacion)
{
        this.init (notificacion.Id, notificacion.Mensaje, notificacion.Valoracion, notificacion.Usuario);
}

private void init (int id
                   , string mensaje, RateGameGen.ApplicationCore.EN.RateDaGame.ValoracionEN valoracion, RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN usuario)
{
        this.Id = id;


        this.Mensaje = mensaje;

        this.Valoracion = valoracion;

        this.Usuario = usuario;
}

public override bool Equals (object obj)
{
        if (obj == null)
                return false;
        NotificacionEN t = obj as NotificacionEN;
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
