// Assembly: Creobit.Backend.Core.dll

namespace Creobit.Backend.Link
{
    // Token: 0x02000033 | TypeDefIndex: 20566
    public interface ILinkCode
    {
        System.String AlreadyLinkedAccountName { get; } // 0x17000032
        System.String get_AlreadyLinkedAccountName(); // 0x0600009B
        System.Void Link(System.String linkKey, System.Action onComplete, Type#6601 onFailure); // 0x0600009C
        System.Void RequestLinkKey(System.Int32 linkKeyLenght, Type#6152 onComplete, System.Action onFailure); // 0x0600009D
    }

    // Token: 0x02000034 | TypeDefIndex: 20567
    public enum LinkCodeError
    {
        Type#38121 value__; // 0x04000056
        Type#39150 IncorrectCode; // 0x04000057
        Type#39150 CanceledByUser; // 0x04000058
        Type#39150 NetworkProblems; // 0x04000059
        Type#39150 AlreadyInUse; // 0x0400005A
    }

}