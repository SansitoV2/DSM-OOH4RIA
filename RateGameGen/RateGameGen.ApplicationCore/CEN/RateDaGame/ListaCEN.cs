

using System;
using System.Text;
using System.Collections.Generic;

using RateGameGen.ApplicationCore.Exceptions;

using RateGameGen.ApplicationCore.EN.RateDaGame;
using RateGameGen.ApplicationCore.IRepository.RateDaGame;


namespace RateGameGen.ApplicationCore.CEN.RateDaGame
{
/*
 *      Definition of the class ListaCEN
 *
 */
public partial class ListaCEN
{
private IListaRepository _IListaRepository;

public ListaCEN(IListaRepository _IListaRepository)
{
        this._IListaRepository = _IListaRepository;
}

public IListaRepository get_IListaRepository ()
{
        return this._IListaRepository;
}

public int New_ (int p_usuario, string p_nombre, System.Collections.Generic.IList<int> p_juego)
{
        ListaEN listaEN = null;
        int oid;

        //Initialized ListaEN
        listaEN = new ListaEN ();

        if (p_usuario != -1) {
                // El argumento p_usuario -> Property usuario es oid = false
                // Lista de oids id
                listaEN.Usuario = new RateGameGen.ApplicationCore.EN.RateDaGame.UsuarioEN ();
                listaEN.Usuario.Id = p_usuario;
        }

        listaEN.Nombre = p_nombre;


        listaEN.Juego = new System.Collections.Generic.List<RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN>();
        if (p_juego != null) {
                foreach (int item in p_juego) {
                        RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN en = new RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN ();
                        en.Id = item;
                        listaEN.Juego.Add (en);
                }
        }

        else{
                listaEN.Juego = new System.Collections.Generic.List<RateGameGen.ApplicationCore.EN.RateDaGame.JuegoEN>();
        }



        oid = _IListaRepository.New_ (listaEN);
        return oid;
}

public void Modify (int p_Lista_OID, string p_nombre)
{
        ListaEN listaEN = null;

        //Initialized ListaEN
        listaEN = new ListaEN ();
        listaEN.Id = p_Lista_OID;
        listaEN.Nombre = p_nombre;
        //Call to ListaRepository

        _IListaRepository.Modify (listaEN);
}

public void Destroy (int id
                     )
{
        _IListaRepository.Destroy (id);
}

public ListaEN ReadOID (int id
                        )
{
        ListaEN listaEN = null;

        listaEN = _IListaRepository.ReadOID (id);
        return listaEN;
}

public System.Collections.Generic.IList<ListaEN> ReadAll (int first, int size)
{
        System.Collections.Generic.IList<ListaEN> list = null;

        list = _IListaRepository.ReadAll (first, size);
        return list;
}
}
}
