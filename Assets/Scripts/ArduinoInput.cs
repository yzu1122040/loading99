using UnityEngine;
using System.IO.Ports;

public class ArduinoInput : MonoBehaviour
{
    SerialPort sp;

    void Start()
    {
        sp = new SerialPort("COM4", 9600);
        sp.NewLine = "\n";
        sp.ReadTimeout = 5;
        sp.Open();

        Debug.Log("Arduino 連線成功 COM4");
    }

    void Update()
    {
        if (sp == null || !sp.IsOpen) return;

        try
        {
            string msg = sp.ReadLine().Trim();
            // Debug.Log("收到：[" + msg + "]");

            if (msg == "A_DOWN")
{
    InputSimulator.leftPressed = true;
    InputSimulator.leftDown = true;
}
else if (msg == "A_UP")
{
    InputSimulator.leftPressed = false;
}
else if (msg == "D_DOWN")
{
    InputSimulator.rightPressed = true;
    InputSimulator.rightDown = true;
}
else if (msg == "D_UP")
{
    InputSimulator.rightPressed = false;
}
        }
        catch
        {
        }
    }

    void OnApplicationQuit()
    {
        if (sp != null && sp.IsOpen)
            sp.Close();
    }
}