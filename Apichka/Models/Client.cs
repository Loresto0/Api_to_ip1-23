using System;
using System.Collections.Generic;

namespace Apichka.Models;

public partial class Client
{
    public int Idclient { get; set; }

    public string Firstname { get; set; } = null!;

    public string Lastname { get; set; } = null!;

    public string Patronomyc { get; set; } = null!;

    public int IdGender { get; set; }

    public virtual Gender IdGenderNavigation { get; set; } = null!;
}
