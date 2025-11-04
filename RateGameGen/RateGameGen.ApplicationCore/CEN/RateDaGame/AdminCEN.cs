

using System;
using System.Text;
using System.Collections.Generic;

using RateGameGen.ApplicationCore.Exceptions;

using RateGameGen.ApplicationCore.EN.RateDaGame;
using RateGameGen.ApplicationCore.IRepository.RateDaGame;


namespace RateGameGen.ApplicationCore.CEN.RateDaGame
{
/*
 *      Definition of the class AdminCEN
 *
 */
public partial class AdminCEN
{
private IAdminRepository _IAdminRepository;

public AdminCEN(IAdminRepository _IAdminRepository)
{
        this._IAdminRepository = _IAdminRepository;
}

public IAdminRepository get_IAdminRepository ()
{
        return this._IAdminRepository;
}

public int New_ (string p_nombre, string p_email, String p_contrasenya, RateGameGen.ApplicationCore.Enumerated.RateDaGame.RangoEnum p_valoracion)
{
        AdminEN adminEN = null;
        int oid;

        //Initialized AdminEN
        adminEN = new AdminEN ();
        adminEN.Nombre = p_nombre;

        adminEN.Email = p_email;

        adminEN.Contrasenya = Utils.Util.GetEncondeMD5 (p_contrasenya);

        adminEN.Valoracion = p_valoracion;



        oid = _IAdminRepository.New_ (adminEN);
        return oid;
}

public void Modify (int p_Admin_OID, string p_nombre, string p_email, String p_contrasenya, RateGameGen.ApplicationCore.Enumerated.RateDaGame.RangoEnum p_valoracion)
{
        AdminEN adminEN = null;

        //Initialized AdminEN
        adminEN = new AdminEN ();
        adminEN.Id = p_Admin_OID;
        adminEN.Nombre = p_nombre;
        adminEN.Email = p_email;
        adminEN.Contrasenya = Utils.Util.GetEncondeMD5 (p_contrasenya);
        adminEN.Valoracion = p_valoracion;
        //Call to AdminRepository

        _IAdminRepository.Modify (adminEN);
}

public void Destroy (int id
                     )
{
        _IAdminRepository.Destroy (id);
}

public AdminEN ReadOID (int id
                        )
{
        AdminEN adminEN = null;

        adminEN = _IAdminRepository.ReadOID (id);
        return adminEN;
}

public System.Collections.Generic.IList<AdminEN> ReadAll (int first, int size)
{
        System.Collections.Generic.IList<AdminEN> list = null;

        list = _IAdminRepository.ReadAll (first, size);
        return list;
}
}
}
