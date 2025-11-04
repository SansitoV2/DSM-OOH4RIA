

using System;
using System.Text;
using System.Collections.Generic;

using RateGameGen.ApplicationCore.Exceptions;

using RateGameGen.ApplicationCore.EN.RateDaGame;
using RateGameGen.ApplicationCore.IRepository.RateDaGame;


namespace RateGameGen.ApplicationCore.CEN.RateDaGame
{
/*
 *      Definition of the class GeneroCEN
 *
 */
public partial class GeneroCEN
{
private IGeneroRepository _IGeneroRepository;

public GeneroCEN(IGeneroRepository _IGeneroRepository)
{
        this._IGeneroRepository = _IGeneroRepository;
}

public IGeneroRepository get_IGeneroRepository ()
{
        return this._IGeneroRepository;
}

public int New_ (string p_nombre, System.Collections.Generic.IList<int> p_juego)
{
        GeneroEN generoEN = null;
        int oid;

        //Initialized GeneroEN
        generoEN = new GeneroEN ();
        generoEN.Nombre = p_nombre;


        generoEN.Juego = new System.Collections.Generic.List<RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN>();
        if (p_juego != null) {
                foreach (int item in p_juego) {
                        RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN en = new RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN ();
                        en.Id = item;
                        generoEN.Juego.Add (en);
                }
        }

        else{
                generoEN.Juego = new System.Collections.Generic.List<RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN>();
        }



        oid = _IGeneroRepository.New_ (generoEN);
        return oid;
}

public void Modify (int p_Genero_OID, string p_nombre)
{
        GeneroEN generoEN = null;

        //Initialized GeneroEN
        generoEN = new GeneroEN ();
        generoEN.Id = p_Genero_OID;
        generoEN.Nombre = p_nombre;
        //Call to GeneroRepository

        _IGeneroRepository.Modify (generoEN);
}

public void Destroy (int id
                     )
{
        _IGeneroRepository.Destroy (id);
}

public GeneroEN ReadOID (int id
                         )
{
        GeneroEN generoEN = null;

        generoEN = _IGeneroRepository.ReadOID (id);
        return generoEN;
}

public System.Collections.Generic.IList<GeneroEN> ReadAll (int first, int size)
{
        System.Collections.Generic.IList<GeneroEN> list = null;

        list = _IGeneroRepository.ReadAll (first, size);
        return list;
}
}
}
