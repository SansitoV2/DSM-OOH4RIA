
using System;
using System.Text;
using System.Collections.Generic;
using RateGameGen.ApplicationCore.Exceptions;
using RateGameGen.ApplicationCore.EN.RateDaGame;
using RateGameGen.ApplicationCore.IRepository.RateDaGame;
using RateGameGen.ApplicationCore.CEN.RateDaGame;
using RateGameGen.ApplicationCore.Utils;



namespace RateGameGen.ApplicationCore.CP.RateDaGame
{
public partial class UsuarioCP : GenericBasicCP
{
public UsuarioCP(GenericSessionCP currentSession)
        : base (currentSession)
{
}

public UsuarioCP(GenericSessionCP currentSession, GenericUnitOfWorkUtils unitUtils)
        : base (currentSession, unitUtils)
{
}
}
}
