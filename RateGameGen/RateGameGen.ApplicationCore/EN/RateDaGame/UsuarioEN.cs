
using System;
// Definición clase UsuarioEN
namespace RateGameGen.ApplicationCore.EN.RateDaGame
{
public partial class UsuarioEN
{
/**
 *	Atributo nombre
 */
private string nombre;



/**
 *	Atributo email
 */
private string email;



/**
 *	Atributo contrasenya
 */
private String contrasenya;



/**
 *	Atributo id
 */
private int id;



/**
 *	Atributo lista
 */
private System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.ListaEN> lista;



/**
 *	Atributo valoracion
 */
private RateGameGen.ApplicationCore.Enumerated.RateDaGame.RangoEnum valoracion;



/**
 *	Atributo valoracion_0
 */
private System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.ValoracionEN> valoracion_0;



/**
 *	Atributo notificacion
 */
private System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.NotificacionEN> notificacion;



/**
 *	Atributo usuario
 */
private System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN> usuario;



/**
 *	Atributo usuario_0
 */
private System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN> usuario_0;






public virtual string Nombre {
        get { return nombre; } set { nombre = value;  }
}



public virtual string Email {
        get { return email; } set { email = value;  }
}



public virtual String Contrasenya {
        get { return contrasenya; } set { contrasenya = value;  }
}



public virtual int Id {
        get { return id; } set { id = value;  }
}



public virtual System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.ListaEN> Lista {
        get { return lista; } set { lista = value;  }
}



public virtual RateGameGen.ApplicationCore.Enumerated.RateDaGame.RangoEnum Valoracion {
        get { return valoracion; } set { valoracion = value;  }
}



public virtual System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.ValoracionEN> Valoracion_0 {
        get { return valoracion_0; } set { valoracion_0 = value;  }
}



public virtual System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.NotificacionEN> Notificacion {
        get { return notificacion; } set { notificacion = value;  }
}



public virtual System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN> Usuario {
        get { return usuario; } set { usuario = value;  }
}



public virtual System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN> Usuario_0 {
        get { return usuario_0; } set { usuario_0 = value;  }
}





public UsuarioEN()
{
        lista = new System.Collections.Generic.List<RateGameGen.ApplicationCore.EN.RateDaGame.ListaEN>();
        valoracion_0 = new System.Collections.Generic.List<RateGameGen.ApplicationCore.EN.RateDaGame.ValoracionEN>();
        notificacion = new System.Collections.Generic.List<RateGameGen.ApplicationCore.EN.RateDaGame.NotificacionEN>();
        usuario = new System.Collections.Generic.List<RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN>();
        usuario_0 = new System.Collections.Generic.List<RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN>();
}



public UsuarioEN(int id, string nombre, string email, String contrasenya, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.ListaEN> lista, RateGameGen.ApplicationCore.Enumerated.RateDaGame.RangoEnum valoracion, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.ValoracionEN> valoracion_0, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.NotificacionEN> notificacion, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN> usuario, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN> usuario_0
                 )
{
        this.init (Id, nombre, email, contrasenya, lista, valoracion, valoracion_0, notificacion, usuario, usuario_0);
}


public UsuarioEN(UsuarioEN usuario)
{
        this.init (usuario.Id, usuario.Nombre, usuario.Email, usuario.Contrasenya, usuario.Lista, usuario.Valoracion, usuario.Valoracion_0, usuario.Notificacion, usuario.Usuario, usuario.Usuario_0);
}

private void init (int id
                   , string nombre, string email, String contrasenya, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.ListaEN> lista, RateGameGen.ApplicationCore.Enumerated.RateDaGame.RangoEnum valoracion, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.ValoracionEN> valoracion_0, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.NotificacionEN> notificacion, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN> usuario, System.Collections.Generic.IList<RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN> usuario_0)
{
        this.Id = id;


        this.Nombre = nombre;

        this.Email = email;

        this.Contrasenya = contrasenya;

        this.Lista = lista;

        this.Valoracion = valoracion;

        this.Valoracion_0 = valoracion_0;

        this.Notificacion = notificacion;

        this.Usuario = usuario;

        this.Usuario_0 = usuario_0;
}

public override bool Equals (object obj)
{
        if (obj == null)
                return false;
        UsuarioEN t = obj as UsuarioEN;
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
