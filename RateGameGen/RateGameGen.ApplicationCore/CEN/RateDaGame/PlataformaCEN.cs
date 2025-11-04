

using System;
using System.Text;
using System.Collections.Generic;

using RateGameGen.ApplicationCore.Exceptions;

using RateGameGen.ApplicationCore.EN.RateDaGame;
using RateGameGen.ApplicationCore.IRepository.RateDaGame;


namespace RateGameGen.ApplicationCore.CEN.RateDaGame
{
/*
 *      Definition of the class PlataformaCEN
 *
 */
public partial class PlataformaCEN
{
private IPlataformaRepository _IPlataformaRepository;

public PlataformaCEN(IPlataformaRepository _IPlataformaRepository)
{
        this._IPlataformaRepository = _IPlataformaRepository;
}

public IPlataformaRepository get_IPlataformaRepository ()
{
        return this._IPlataformaRepository;
}

public int New_ (string p_nombre, System.Collections.Generic.IList<int> p_juego)
{
        PlataformaEN plataformaEN = null;
        int oid;

        //Initialized PlataformaEN
        plataformaEN = new PlataformaEN ();
        plataformaEN.Nombre = p_nombre;


        plataformaEN.Juego = new System.Collections.Generic.List<RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN>();
        if (p_juego != null) {
                foreach (int item in p_juego) {
                        RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN en = new RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN ();
                        en.Id = item;
                        plataformaEN.Juego.Add (en);
                }
        }

        else{
                plataformaEN.Juego = new System.Collections.Generic.List<RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN>();
        }



        oid = _IPlataformaRepository.New_ (plataformaEN);
        return oid;
}

public void Modify (int p_Plataforma_OID, string p_nombre)
{
        PlataformaEN plataformaEN = null;

        //Initialized PlataformaEN
        plataformaEN = new PlataformaEN ();
        plataformaEN.Id = p_Plataforma_OID;
        plataformaEN.Nombre = p_nombre;
        //Call to PlataformaRepository

        _IPlataformaRepository.Modify (plataformaEN);
}

public void Destroy (int id
                     )
{
        _IPlataformaRepository.Destroy (id);
}

public PlataformaEN ReadOID (int id
                             )
{
        PlataformaEN plataformaEN = null;

        plataformaEN = _IPlataformaRepository.ReadOID (id);
        return plataformaEN;
}

public System.Collections.Generic.IList<PlataformaEN> ReadAll (int first, int size)
{
        System.Collections.Generic.IList<PlataformaEN> list = null;

        list = _IPlataformaRepository.ReadAll (first, size);
        return list;
}
}
}
