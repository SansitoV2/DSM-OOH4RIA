

using System;
using System.Text;
using System.Collections.Generic;

using RateGameGen.ApplicationCore.Exceptions;

using RateGameGen.ApplicationCore.EN.RateDaGame;
using RateGameGen.ApplicationCore.IRepository.RateDaGame;


namespace RateGameGen.ApplicationCore.CEN.RateDaGame
{
/*
 *      Definition of the class ValoracionCEN
 *
 */
public partial class ValoracionCEN
{
private IValoracionRepository _IValoracionRepository;

public ValoracionCEN(IValoracionRepository _IValoracionRepository)
{
        this._IValoracionRepository = _IValoracionRepository;
}

public IValoracionRepository get_IValoracionRepository ()
{
        return this._IValoracionRepository;
}

public int New_ (System.Collections.Generic.IList<int> p_puntuacion, string p_resenya, int p_usuario, int p_juego)
{
        ValoracionEN valoracionEN = null;
        int oid;

        //Initialized ValoracionEN
        valoracionEN = new ValoracionEN ();
        valoracionEN.Puntuacion = p_puntuacion;

        valoracionEN.Resenya = p_resenya;


        if (p_usuario != -1) {
                // El argumento p_usuario -> Property usuario es oid = false
                // Lista de oids id
                valoracionEN.Usuario = new RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN ();
                valoracionEN.Usuario.Id = p_usuario;
        }


        if (p_juego != -1) {
                // El argumento p_juego -> Property juego es oid = false
                // Lista de oids id
                valoracionEN.Juego = new RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN ();
                valoracionEN.Juego.Id = p_juego;
        }



        oid = _IValoracionRepository.New_ (valoracionEN);
        return oid;
}

public void Modify (int p_Valoracion_OID, System.Collections.Generic.IList<int> p_puntuacion, string p_resenya)
{
        ValoracionEN valoracionEN = null;

        //Initialized ValoracionEN
        valoracionEN = new ValoracionEN ();
        valoracionEN.Id = p_Valoracion_OID;
        valoracionEN.Puntuacion = p_puntuacion;
        valoracionEN.Resenya = p_resenya;
        //Call to ValoracionRepository

        _IValoracionRepository.Modify (valoracionEN);
}

public void Destroy (int id
                     )
{
        _IValoracionRepository.Destroy (id);
}

public ValoracionEN ReadOID (int id
                             )
{
        ValoracionEN valoracionEN = null;

        valoracionEN = _IValoracionRepository.ReadOID (id);
        return valoracionEN;
}

public System.Collections.Generic.IList<ValoracionEN> ReadAll (int first, int size)
{
        System.Collections.Generic.IList<ValoracionEN> list = null;

        list = _IValoracionRepository.ReadAll (first, size);
        return list;
}
}
}
