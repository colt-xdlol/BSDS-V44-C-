namespace BSDS.Logic;

public static class LogicStringUtil
{
    public static byte[] GetBytes(string value) => System.Text.Encoding.UTF8.GetBytes(value);
    public static int GetByteLength(byte[] bytes) => bytes.Length;
}
