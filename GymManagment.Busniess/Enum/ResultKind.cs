using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.Busniess.Enum
{
    public enum ResultKind
    {
        Ok,
        NotFound,
        Conflict,

        ValidationFailed,
        Forbidden,
    }
}
