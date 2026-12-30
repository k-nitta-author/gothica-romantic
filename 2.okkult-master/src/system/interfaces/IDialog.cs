using System.Collections.Generic;

namespace Okkult.System
{


    public interface IDialogItem
    {
        string Body { get; set; }
    }


    public interface IDialog
    {
        string Title { get; set; }

        Dictionary<string, IDialogItem[]> Topics { get; set; }


    }
}