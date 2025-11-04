

using System;
using System.Text;
using System.Collections.Generic;

using RateGameGen.ApplicationCore.Exceptions;

using RateGameGen.ApplicationCore.EN.RateDaGame;
using RateGameGen.ApplicationCore.IRepository.RateDaGame;


namespace RateGameGen.ApplicationCore.CEN.RateDaGame
{
/*
 *      Definition of the class NotificacionCEN
 *
 */
public partial class NotificacionCEN
{
private INotificacionRepository _INotificacionRepository;

public NotificacionCEN(INotificacionRepository _INotificacionRepository)
{
        this._INotificacionRepository = _INotificacionRepository;
}

public INotificacionRepository get_INotificacionRepository ()
{
        return this._INotificacionRepository;
}

public int New_ (string p_mensaje, int p_valoracion, int p_usuario)
{
        NotificacionEN notificacionEN = null;
        int oid;

        //Initialized NotificacionEN
        notificacionEN = new NotificacionEN ();
        notificacionEN.Mensaje = p_mensaje;


        if (p_valoracion != -1) {
                // El argumento p_valoracion -> Property valoracion es oid = false
                // Lista de oids id
                notificacionEN.Valoracion = new RateGameGen.ApplicationCore.EN.RateDaGame.ValoracionEN ();
                notificacionEN.Valoracion.Id = p_valoracion;
        }


        if (p_usuario != -1) {
                // El argumento p_usuario -> Property usuario es oid = false
                // Lista de oids id
                notificacionEN.Usuario = new RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN ();
                notificacionEN.Usuario.Id = p_usuario;
        }



        oid = _INotificacionRepository.New_ (notificacionEN);
        return oid;
}

public void Modify (int p_Notificacion_OID, string p_mensaje)
{
        NotificacionEN notificacionEN = null;

        //Initialized NotificacionEN
        notificacionEN = new NotificacionEN ();
        notificacionEN.Id = p_Notificacion_OID;
        notificacionEN.Mensaje = p_mensaje;
        //Call to NotificacionRepository

        _INotificacionRepository.Modify (notificacionEN);
}

public void Destroy (int id
                     )
{
        _INotificacionRepository.Destroy (id);
}

public NotificacionEN ReadOID (int id
                               )
{
        NotificacionEN notificacionEN = null;

        notificacionEN = _INotificacionRepository.ReadOID (id);
        return notificacionEN;
}

public System.Collections.Generic.IList<NotificacionEN> ReadAll (int first, int size)
{
        System.Collections.Generic.IList<NotificacionEN> list = null;

        list = _INotificacionRepository.ReadAll (first, size);
        return list;
}
}
}
