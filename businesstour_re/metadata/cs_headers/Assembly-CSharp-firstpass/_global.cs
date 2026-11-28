// Assembly: Assembly-CSharp-firstpass.dll

// Token: 0x02000001 | TypeDefIndex: 13627
internal class <Module>
{
}

// Token: 0x02000002 | TypeDefIndex: 13628
internal class LabelEffect
{
    Type#28953 enabled; // 0x04000001
    Type#30102 color; // 0x04000002
    Type#49078 distance; // 0x04000003
    Type#38105 padding; // 0x04000004
    internal System.Void .ctor(System.Boolean enabled, UnityEngine.Color color, System.Int32 padding); // 0x06000001
    internal System.Void .ctor(System.Boolean enabled, UnityEngine.Color color, UnityEngine.Vector2 distance); // 0x06000002
}

// Token: 0x02000003 | TypeDefIndex: 13631
public class EasingFunction
{
    Type#44822 NATURAL_LOG_OF_2; // 0x04000005
    public static System.Single Linear(System.Single start, System.Single end, System.Single value); // 0x06000003
    public static System.Single Spring(System.Single start, System.Single end, System.Single value); // 0x06000004
    public static System.Single EaseInQuad(System.Single start, System.Single end, System.Single value); // 0x06000005
    public static System.Single EaseOutQuad(System.Single start, System.Single end, System.Single value); // 0x06000006
    public static System.Single EaseInOutQuad(System.Single start, System.Single end, System.Single value); // 0x06000007
    public static System.Single EaseInCubic(System.Single start, System.Single end, System.Single value); // 0x06000008
    public static System.Single EaseOutCubic(System.Single start, System.Single end, System.Single value); // 0x06000009
    public static System.Single EaseInOutCubic(System.Single start, System.Single end, System.Single value); // 0x0600000A
    public static System.Single EaseInQuart(System.Single start, System.Single end, System.Single value); // 0x0600000B
    public static System.Single EaseOutQuart(System.Single start, System.Single end, System.Single value); // 0x0600000C
    public static System.Single EaseInOutQuart(System.Single start, System.Single end, System.Single value); // 0x0600000D
    public static System.Single EaseInQuint(System.Single start, System.Single end, System.Single value); // 0x0600000E
    public static System.Single EaseOutQuint(System.Single start, System.Single end, System.Single value); // 0x0600000F
    public static System.Single EaseInOutQuint(System.Single start, System.Single end, System.Single value); // 0x06000010
    public static System.Single EaseInSine(System.Single start, System.Single end, System.Single value); // 0x06000011
    public static System.Single EaseOutSine(System.Single start, System.Single end, System.Single value); // 0x06000012
    public static System.Single EaseInOutSine(System.Single start, System.Single end, System.Single value); // 0x06000013
    public static System.Single EaseInExpo(System.Single start, System.Single end, System.Single value); // 0x06000014
    public static System.Single EaseOutExpo(System.Single start, System.Single end, System.Single value); // 0x06000015
    public static System.Single EaseInOutExpo(System.Single start, System.Single end, System.Single value); // 0x06000016
    public static System.Single EaseInCirc(System.Single start, System.Single end, System.Single value); // 0x06000017
    public static System.Single EaseOutCirc(System.Single start, System.Single end, System.Single value); // 0x06000018
    public static System.Single EaseInOutCirc(System.Single start, System.Single end, System.Single value); // 0x06000019
    public static System.Single EaseInBounce(System.Single start, System.Single end, System.Single value); // 0x0600001A
    public static System.Single EaseOutBounce(System.Single start, System.Single end, System.Single value); // 0x0600001B
    public static System.Single EaseInOutBounce(System.Single start, System.Single end, System.Single value); // 0x0600001C
    public static System.Single EaseInBack(System.Single start, System.Single end, System.Single value); // 0x0600001D
    public static System.Single EaseOutBack(System.Single start, System.Single end, System.Single value); // 0x0600001E
    public static System.Single EaseInOutBack(System.Single start, System.Single end, System.Single value); // 0x0600001F
    public static System.Single EaseInElastic(System.Single start, System.Single end, System.Single value); // 0x06000020
    public static System.Single EaseOutElastic(System.Single start, System.Single end, System.Single value); // 0x06000021
    public static System.Single EaseInOutElastic(System.Single start, System.Single end, System.Single value); // 0x06000022
    public static System.Single LinearD(System.Single start, System.Single end, System.Single value); // 0x06000023
    public static System.Single EaseInQuadD(System.Single start, System.Single end, System.Single value); // 0x06000024
    public static System.Single EaseOutQuadD(System.Single start, System.Single end, System.Single value); // 0x06000025
    public static System.Single EaseInOutQuadD(System.Single start, System.Single end, System.Single value); // 0x06000026
    public static System.Single EaseInCubicD(System.Single start, System.Single end, System.Single value); // 0x06000027
    public static System.Single EaseOutCubicD(System.Single start, System.Single end, System.Single value); // 0x06000028
    public static System.Single EaseInOutCubicD(System.Single start, System.Single end, System.Single value); // 0x06000029
    public static System.Single EaseInQuartD(System.Single start, System.Single end, System.Single value); // 0x0600002A
    public static System.Single EaseOutQuartD(System.Single start, System.Single end, System.Single value); // 0x0600002B
    public static System.Single EaseInOutQuartD(System.Single start, System.Single end, System.Single value); // 0x0600002C
    public static System.Single EaseInQuintD(System.Single start, System.Single end, System.Single value); // 0x0600002D
    public static System.Single EaseOutQuintD(System.Single start, System.Single end, System.Single value); // 0x0600002E
    public static System.Single EaseInOutQuintD(System.Single start, System.Single end, System.Single value); // 0x0600002F
    public static System.Single EaseInSineD(System.Single start, System.Single end, System.Single value); // 0x06000030
    public static System.Single EaseOutSineD(System.Single start, System.Single end, System.Single value); // 0x06000031
    public static System.Single EaseInOutSineD(System.Single start, System.Single end, System.Single value); // 0x06000032
    public static System.Single EaseInExpoD(System.Single start, System.Single end, System.Single value); // 0x06000033
    public static System.Single EaseOutExpoD(System.Single start, System.Single end, System.Single value); // 0x06000034
    public static System.Single EaseInOutExpoD(System.Single start, System.Single end, System.Single value); // 0x06000035
    public static System.Single EaseInCircD(System.Single start, System.Single end, System.Single value); // 0x06000036
    public static System.Single EaseOutCircD(System.Single start, System.Single end, System.Single value); // 0x06000037
    public static System.Single EaseInOutCircD(System.Single start, System.Single end, System.Single value); // 0x06000038
    public static System.Single EaseInBounceD(System.Single start, System.Single end, System.Single value); // 0x06000039
    public static System.Single EaseOutBounceD(System.Single start, System.Single end, System.Single value); // 0x0600003A
    public static System.Single EaseInOutBounceD(System.Single start, System.Single end, System.Single value); // 0x0600003B
    public static System.Single EaseInBackD(System.Single start, System.Single end, System.Single value); // 0x0600003C
    public static System.Single EaseOutBackD(System.Single start, System.Single end, System.Single value); // 0x0600003D
    public static System.Single EaseInOutBackD(System.Single start, System.Single end, System.Single value); // 0x0600003E
    public static System.Single EaseInElasticD(System.Single start, System.Single end, System.Single value); // 0x0600003F
    public static System.Single EaseOutElasticD(System.Single start, System.Single end, System.Single value); // 0x06000040
    public static System.Single EaseInOutElasticD(System.Single start, System.Single end, System.Single value); // 0x06000041
    public static System.Single SpringD(System.Single start, System.Single end, System.Single value); // 0x06000042
    public static Function GetEasingFunction(Ease easingFunction); // 0x06000043
    public static Function GetEasingFunctionDerivative(Ease easingFunction); // 0x06000044
    public System.Void .ctor(); // 0x06000045

    // Token: 0x02000004 | TypeDefIndex: 13629
    public enum Ease
    {
        Type#38121 value__; // 0x04000006
        Type#52786 EaseInQuad; // 0x04000007
        Type#52786 EaseOutQuad; // 0x04000008
        Type#52786 EaseInOutQuad; // 0x04000009
        Type#52786 EaseInCubic; // 0x0400000A
        Type#52786 EaseOutCubic; // 0x0400000B
        Type#52786 EaseInOutCubic; // 0x0400000C
        Type#52786 EaseInQuart; // 0x0400000D
        Type#52786 EaseOutQuart; // 0x0400000E
        Type#52786 EaseInOutQuart; // 0x0400000F
        Type#52786 EaseInQuint; // 0x04000010
        Type#52786 EaseOutQuint; // 0x04000011
        Type#52786 EaseInOutQuint; // 0x04000012
        Type#52786 EaseInSine; // 0x04000013
        Type#52786 EaseOutSine; // 0x04000014
        Type#52786 EaseInOutSine; // 0x04000015
        Type#52786 EaseInExpo; // 0x04000016
        Type#52786 EaseOutExpo; // 0x04000017
        Type#52786 EaseInOutExpo; // 0x04000018
        Type#52786 EaseInCirc; // 0x04000019
        Type#52786 EaseOutCirc; // 0x0400001A
        Type#52786 EaseInOutCirc; // 0x0400001B
        Type#52786 Linear; // 0x0400001C
        Type#52786 Spring; // 0x0400001D
        Type#52786 EaseInBounce; // 0x0400001E
        Type#52786 EaseOutBounce; // 0x0400001F
        Type#52786 EaseInOutBounce; // 0x04000020
        Type#52786 EaseInBack; // 0x04000021
        Type#52786 EaseOutBack; // 0x04000022
        Type#52786 EaseInOutBack; // 0x04000023
        Type#52786 EaseInElastic; // 0x04000024
        Type#52786 EaseOutElastic; // 0x04000025
        Type#52786 EaseInOutElastic; // 0x04000026
    }

    // Token: 0x02000005 | TypeDefIndex: 13630
    public sealed class Function : System.MulticastDelegate
    {
        public System.Void .ctor(System.Object object, System.IntPtr method); // 0x06000046
        public virtual System.Single Invoke(System.Single s, System.Single e, System.Single v); // 0x06000047
        public virtual System.IAsyncResult BeginInvoke(System.Single s, System.Single e, System.Single v, System.AsyncCallback callback, System.Object object); // 0x06000048
        public virtual System.Single EndInvoke(System.IAsyncResult result); // 0x06000049
    }
}

// Token: 0x02000006 | TypeDefIndex: 13642
public class iTween : UnityEngine.MonoBehaviour
{
    Type#17908 tweens; // 0x04000027
    Type#45727 id; // 0x04000028
    Type#45727 type; // 0x04000029
    Type#45727 method; // 0x0400002A
    Type#59348 easeType; // 0x0400002B
    Type#44809 time; // 0x0400002C
    Type#44809 delay; // 0x0400002D
    Type#59354 loopType; // 0x0400002E
    Type#28953 isRunning; // 0x0400002F
    Type#28953 isPaused; // 0x04000030
    Type#45727 _name; // 0x04000031
    Type#44806 runningTime; // 0x04000032
    Type#44806 percentage; // 0x04000033
    Type#44806 delayStarted; // 0x04000034
    Type#28949 kinematic; // 0x04000035
    Type#28949 isLocal; // 0x04000036
    Type#28949 loop; // 0x04000037
    Type#28949 reverse; // 0x04000038
    Type#28949 wasPaused; // 0x04000039
    Type#28949 physics; // 0x0400003A
    Type#34688 tweenArguments; // 0x0400003B
    Type#45184 space; // 0x0400003C
    Type#59352 ease; // 0x0400003D
    Type#59343 apply; // 0x0400003E
    Type#28304 audioSource; // 0x0400003F
    Type#26851 vector3s; // 0x04000040
    Type#26843 vector2s; // 0x04000041
    Type#27098 colors; // 0x04000042
    Type#26653 floats; // 0x04000043
    Type#26594 rects; // 0x04000044
    Type#59345 path; // 0x04000045
    Type#49107 preUpdate; // 0x04000046
    Type#49107 postUpdate; // 0x04000047
    Type#59358 namedcolorvalue; // 0x04000048
    Type#44806 lastRealTime; // 0x04000049
    Type#28949 useRealTime; // 0x0400004A
    Type#47189 thisTransform; // 0x0400004B
    public static System.Void Init(UnityEngine.GameObject target); // 0x0600004A
    public static System.Void ValueTo(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x0600004B
    public static System.Void FadeFrom(UnityEngine.GameObject target, System.Single alpha, System.Single time); // 0x0600004C
    public static System.Void FadeFrom(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x0600004D
    public static System.Void FadeTo(UnityEngine.GameObject target, System.Single alpha, System.Single time); // 0x0600004E
    public static System.Void FadeTo(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x0600004F
    public static System.Void ColorFrom(UnityEngine.GameObject target, UnityEngine.Color color, System.Single time); // 0x06000050
    public static System.Void ColorFrom(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x06000051
    public static System.Void ColorTo(UnityEngine.GameObject target, UnityEngine.Color color, System.Single time); // 0x06000052
    public static System.Void ColorTo(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x06000053
    public static System.Void AudioFrom(UnityEngine.GameObject target, System.Single volume, System.Single pitch, System.Single time); // 0x06000054
    public static System.Void AudioFrom(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x06000055
    public static System.Void AudioTo(UnityEngine.GameObject target, System.Single volume, System.Single pitch, System.Single time); // 0x06000056
    public static System.Void AudioTo(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x06000057
    public static System.Void Stab(UnityEngine.GameObject target, UnityEngine.AudioClip audioclip, System.Single delay); // 0x06000058
    public static System.Void Stab(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x06000059
    public static System.Void LookFrom(UnityEngine.GameObject target, UnityEngine.Vector3 looktarget, System.Single time); // 0x0600005A
    public static System.Void LookFrom(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x0600005B
    public static System.Void LookTo(UnityEngine.GameObject target, UnityEngine.Vector3 looktarget, System.Single time); // 0x0600005C
    public static System.Void LookTo(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x0600005D
    public static System.Void MoveTo(UnityEngine.GameObject target, UnityEngine.Vector3 position, System.Single time); // 0x0600005E
    public static System.Void MoveTo(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x0600005F
    public static System.Void MoveFrom(UnityEngine.GameObject target, UnityEngine.Vector3 position, System.Single time); // 0x06000060
    public static System.Void MoveFrom(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x06000061
    public static System.Void MoveAdd(UnityEngine.GameObject target, UnityEngine.Vector3 amount, System.Single time); // 0x06000062
    public static System.Void MoveAdd(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x06000063
    public static System.Void MoveBy(UnityEngine.GameObject target, UnityEngine.Vector3 amount, System.Single time); // 0x06000064
    public static System.Void MoveBy(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x06000065
    public static System.Void ScaleTo(UnityEngine.GameObject target, UnityEngine.Vector3 scale, System.Single time); // 0x06000066
    public static System.Void ScaleTo(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x06000067
    public static System.Void ScaleFrom(UnityEngine.GameObject target, UnityEngine.Vector3 scale, System.Single time); // 0x06000068
    public static System.Void ScaleFrom(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x06000069
    public static System.Void ScaleAdd(UnityEngine.GameObject target, UnityEngine.Vector3 amount, System.Single time); // 0x0600006A
    public static System.Void ScaleAdd(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x0600006B
    public static System.Void ScaleBy(UnityEngine.GameObject target, UnityEngine.Vector3 amount, System.Single time); // 0x0600006C
    public static System.Void ScaleBy(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x0600006D
    public static System.Void RotateTo(UnityEngine.GameObject target, UnityEngine.Vector3 rotation, System.Single time); // 0x0600006E
    public static System.Void RotateTo(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x0600006F
    public static System.Void RotateFrom(UnityEngine.GameObject target, UnityEngine.Vector3 rotation, System.Single time); // 0x06000070
    public static System.Void RotateFrom(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x06000071
    public static System.Void RotateAdd(UnityEngine.GameObject target, UnityEngine.Vector3 amount, System.Single time); // 0x06000072
    public static System.Void RotateAdd(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x06000073
    public static System.Void RotateBy(UnityEngine.GameObject target, UnityEngine.Vector3 amount, System.Single time); // 0x06000074
    public static System.Void RotateBy(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x06000075
    public static System.Void ShakePosition(UnityEngine.GameObject target, UnityEngine.Vector3 amount, System.Single time); // 0x06000076
    public static System.Void ShakePosition(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x06000077
    public static System.Void ShakeScale(UnityEngine.GameObject target, UnityEngine.Vector3 amount, System.Single time); // 0x06000078
    public static System.Void ShakeScale(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x06000079
    public static System.Void ShakeRotation(UnityEngine.GameObject target, UnityEngine.Vector3 amount, System.Single time); // 0x0600007A
    public static System.Void ShakeRotation(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x0600007B
    public static System.Void PunchPosition(UnityEngine.GameObject target, UnityEngine.Vector3 amount, System.Single time); // 0x0600007C
    public static System.Void PunchPosition(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x0600007D
    public static System.Void PunchRotation(UnityEngine.GameObject target, UnityEngine.Vector3 amount, System.Single time); // 0x0600007E
    public static System.Void PunchRotation(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x0600007F
    public static System.Void PunchScale(UnityEngine.GameObject target, UnityEngine.Vector3 amount, System.Single time); // 0x06000080
    public static System.Void PunchScale(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x06000081
    private System.Void GenerateTargets(); // 0x06000082
    private System.Void GenerateRectTargets(); // 0x06000083
    private System.Void GenerateColorTargets(); // 0x06000084
    private System.Void GenerateVector3Targets(); // 0x06000085
    private System.Void GenerateVector2Targets(); // 0x06000086
    private System.Void GenerateFloatTargets(); // 0x06000087
    private System.Void GenerateColorToTargets(); // 0x06000088
    private System.Void GenerateAudioToTargets(); // 0x06000089
    private System.Void GenerateStabTargets(); // 0x0600008A
    private System.Void GenerateLookToTargets(); // 0x0600008B
    private System.Void GenerateMoveToPathTargets(); // 0x0600008C
    private System.Void GenerateMoveToTargets(); // 0x0600008D
    private System.Void GenerateMoveByTargets(); // 0x0600008E
    private System.Void GenerateScaleToTargets(); // 0x0600008F
    private System.Void GenerateScaleByTargets(); // 0x06000090
    private System.Void GenerateScaleAddTargets(); // 0x06000091
    private System.Void GenerateRotateToTargets(); // 0x06000092
    private System.Void GenerateRotateAddTargets(); // 0x06000093
    private System.Void GenerateRotateByTargets(); // 0x06000094
    private System.Void GenerateShakePositionTargets(); // 0x06000095
    private System.Void GenerateShakeScaleTargets(); // 0x06000096
    private System.Void GenerateShakeRotationTargets(); // 0x06000097
    private System.Void GeneratePunchPositionTargets(); // 0x06000098
    private System.Void GeneratePunchRotationTargets(); // 0x06000099
    private System.Void GeneratePunchScaleTargets(); // 0x0600009A
    private System.Void ApplyRectTargets(); // 0x0600009B
    private System.Void ApplyColorTargets(); // 0x0600009C
    private System.Void ApplyVector3Targets(); // 0x0600009D
    private System.Void ApplyVector2Targets(); // 0x0600009E
    private System.Void ApplyFloatTargets(); // 0x0600009F
    private System.Void ApplyColorToTargets(); // 0x060000A0
    private System.Void ApplyAudioToTargets(); // 0x060000A1
    private System.Void ApplyStabTargets(); // 0x060000A2
    private System.Void ApplyMoveToPathTargets(); // 0x060000A3
    private System.Void ApplyMoveToTargets(); // 0x060000A4
    private System.Void ApplyMoveByTargets(); // 0x060000A5
    private System.Void ApplyScaleToTargets(); // 0x060000A6
    private System.Void ApplyLookToTargets(); // 0x060000A7
    private System.Void ApplyRotateToTargets(); // 0x060000A8
    private System.Void ApplyRotateAddTargets(); // 0x060000A9
    private System.Void ApplyShakePositionTargets(); // 0x060000AA
    private System.Void ApplyShakeScaleTargets(); // 0x060000AB
    private System.Void ApplyShakeRotationTargets(); // 0x060000AC
    private System.Void ApplyPunchPositionTargets(); // 0x060000AD
    private System.Void ApplyPunchRotationTargets(); // 0x060000AE
    private System.Void ApplyPunchScaleTargets(); // 0x060000AF
    private System.Collections.IEnumerator TweenDelay(); // 0x060000B0
    private System.Void TweenStart(); // 0x060000B1
    private System.Collections.IEnumerator TweenRestart(); // 0x060000B2
    private System.Void TweenUpdate(); // 0x060000B3
    private System.Void TweenComplete(); // 0x060000B4
    private System.Void TweenLoop(); // 0x060000B5
    public static UnityEngine.Rect RectUpdate(UnityEngine.Rect currentValue, UnityEngine.Rect targetValue, System.Single speed); // 0x060000B6
    public static UnityEngine.Vector3 Vector3Update(UnityEngine.Vector3 currentValue, UnityEngine.Vector3 targetValue, System.Single speed); // 0x060000B7
    public static UnityEngine.Vector2 Vector2Update(UnityEngine.Vector2 currentValue, UnityEngine.Vector2 targetValue, System.Single speed); // 0x060000B8
    public static System.Single FloatUpdate(System.Single currentValue, System.Single targetValue, System.Single speed); // 0x060000B9
    public static System.Void FadeUpdate(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x060000BA
    public static System.Void FadeUpdate(UnityEngine.GameObject target, System.Single alpha, System.Single time); // 0x060000BB
    public static System.Void ColorUpdate(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x060000BC
    public static System.Void ColorUpdate(UnityEngine.GameObject target, UnityEngine.Color color, System.Single time); // 0x060000BD
    public static System.Void AudioUpdate(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x060000BE
    public static System.Void AudioUpdate(UnityEngine.GameObject target, System.Single volume, System.Single pitch, System.Single time); // 0x060000BF
    public static System.Void RotateUpdate(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x060000C0
    public static System.Void RotateUpdate(UnityEngine.GameObject target, UnityEngine.Vector3 rotation, System.Single time); // 0x060000C1
    public static System.Void ScaleUpdate(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x060000C2
    public static System.Void ScaleUpdate(UnityEngine.GameObject target, UnityEngine.Vector3 scale, System.Single time); // 0x060000C3
    public static System.Void MoveUpdate(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x060000C4
    public static System.Void MoveUpdate(UnityEngine.GameObject target, UnityEngine.Vector3 position, System.Single time); // 0x060000C5
    public static System.Void LookUpdate(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x060000C6
    public static System.Void LookUpdate(UnityEngine.GameObject target, UnityEngine.Vector3 looktarget, System.Single time); // 0x060000C7
    public static System.Single PathLength(Type#26784 path); // 0x060000C8
    public static System.Single PathLength(Type#26850 path); // 0x060000C9
    public static System.Void PutOnPath(UnityEngine.GameObject target, Type#26850 path, System.Single percent); // 0x060000CA
    public static System.Void PutOnPath(UnityEngine.Transform target, Type#26850 path, System.Single percent); // 0x060000CB
    public static System.Void PutOnPath(UnityEngine.GameObject target, Type#26784 path, System.Single percent); // 0x060000CC
    public static System.Void PutOnPath(UnityEngine.Transform target, Type#26784 path, System.Single percent); // 0x060000CD
    public static UnityEngine.Vector3 PointOnPath(Type#26784 path, System.Single percent); // 0x060000CE
    public static System.Void DrawLine(Type#26850 line); // 0x060000CF
    public static System.Void DrawLine(Type#26850 line, UnityEngine.Color color); // 0x060000D0
    public static System.Void DrawLine(Type#26784 line); // 0x060000D1
    public static System.Void DrawLine(Type#26784 line, UnityEngine.Color color); // 0x060000D2
    public static System.Void DrawLineGizmos(Type#26850 line); // 0x060000D3
    public static System.Void DrawLineGizmos(Type#26850 line, UnityEngine.Color color); // 0x060000D4
    public static System.Void DrawLineGizmos(Type#26784 line); // 0x060000D5
    public static System.Void DrawLineGizmos(Type#26784 line, UnityEngine.Color color); // 0x060000D6
    public static System.Void DrawLineHandles(Type#26850 line); // 0x060000D7
    public static System.Void DrawLineHandles(Type#26850 line, UnityEngine.Color color); // 0x060000D8
    public static System.Void DrawLineHandles(Type#26784 line); // 0x060000D9
    public static System.Void DrawLineHandles(Type#26784 line, UnityEngine.Color color); // 0x060000DA
    public static UnityEngine.Vector3 PointOnPath(Type#26850 path, System.Single percent); // 0x060000DB
    public static System.Void DrawPath(Type#26850 path); // 0x060000DC
    public static System.Void DrawPath(Type#26850 path, UnityEngine.Color color); // 0x060000DD
    public static System.Void DrawPath(Type#26784 path); // 0x060000DE
    public static System.Void DrawPath(Type#26784 path, UnityEngine.Color color); // 0x060000DF
    public static System.Void DrawPathGizmos(Type#26850 path); // 0x060000E0
    public static System.Void DrawPathGizmos(Type#26850 path, UnityEngine.Color color); // 0x060000E1
    public static System.Void DrawPathGizmos(Type#26784 path); // 0x060000E2
    public static System.Void DrawPathGizmos(Type#26784 path, UnityEngine.Color color); // 0x060000E3
    public static System.Void DrawPathHandles(Type#26850 path); // 0x060000E4
    public static System.Void DrawPathHandles(Type#26850 path, UnityEngine.Color color); // 0x060000E5
    public static System.Void DrawPathHandles(Type#26784 path); // 0x060000E6
    public static System.Void DrawPathHandles(Type#26784 path, UnityEngine.Color color); // 0x060000E7
    public static System.Void Resume(UnityEngine.GameObject target); // 0x060000E8
    public static System.Void Resume(UnityEngine.GameObject target, System.Boolean includechildren); // 0x060000E9
    public static System.Void Resume(UnityEngine.GameObject target, System.String type); // 0x060000EA
    public static System.Void Resume(UnityEngine.GameObject target, System.String type, System.Boolean includechildren); // 0x060000EB
    public static System.Void Resume(); // 0x060000EC
    public static System.Void Resume(System.String type); // 0x060000ED
    public static System.Void Pause(UnityEngine.GameObject target); // 0x060000EE
    public static System.Void Pause(UnityEngine.GameObject target, System.Boolean includechildren); // 0x060000EF
    public static System.Void Pause(UnityEngine.GameObject target, System.String type); // 0x060000F0
    public static System.Void Pause(UnityEngine.GameObject target, System.String type, System.Boolean includechildren); // 0x060000F1
    public static System.Void Pause(); // 0x060000F2
    public static System.Void Pause(System.String type); // 0x060000F3
    public static System.Int32 Count(); // 0x060000F4
    public static System.Int32 Count(System.String type); // 0x060000F5
    public static System.Int32 Count(UnityEngine.GameObject target); // 0x060000F6
    public static System.Int32 Count(UnityEngine.GameObject target, System.String type); // 0x060000F7
    public static System.Void Stop(); // 0x060000F8
    public static System.Void Stop(System.String type); // 0x060000F9
    public static System.Void StopByName(System.String name); // 0x060000FA
    public static System.Void Stop(UnityEngine.GameObject target); // 0x060000FB
    public static System.Void Stop(UnityEngine.GameObject target, System.Boolean includechildren); // 0x060000FC
    public static System.Void Stop(UnityEngine.GameObject target, System.String type); // 0x060000FD
    public static System.Void StopByName(UnityEngine.GameObject target, System.String name); // 0x060000FE
    public static System.Void Stop(UnityEngine.GameObject target, System.String type, System.Boolean includechildren); // 0x060000FF
    public static System.Void StopByName(UnityEngine.GameObject target, System.String name, System.Boolean includechildren); // 0x06000100
    public static System.Collections.Hashtable Hash(Type#26517 args); // 0x06000101
    private System.Void .ctor(System.Collections.Hashtable h); // 0x06000102
    private System.Void Awake(); // 0x06000103
    private System.Collections.IEnumerator Start(); // 0x06000104
    private System.Void Update(); // 0x06000105
    private System.Void FixedUpdate(); // 0x06000106
    private System.Void LateUpdate(); // 0x06000107
    private System.Void OnEnable(); // 0x06000108
    private System.Void OnDisable(); // 0x06000109
    private static System.Void DrawLineHelper(Type#26850 line, UnityEngine.Color color, System.String method); // 0x0600010A
    private static System.Void DrawPathHelper(Type#26850 path, UnityEngine.Color color, System.String method); // 0x0600010B
    private static Type#26850 PathControlPointGenerator(Type#26850 path); // 0x0600010C
    private static UnityEngine.Vector3 Interp(Type#26850 pts, System.Single t); // 0x0600010D
    private static System.Void Launch(UnityEngine.GameObject target, System.Collections.Hashtable args); // 0x0600010E
    private static System.Collections.Hashtable CleanArgs(System.Collections.Hashtable args); // 0x0600010F
    private static System.String GenerateID(); // 0x06000110
    private System.Void RetrieveArgs(); // 0x06000111
    private System.Void GetEasingFunction(); // 0x06000112
    private System.Void UpdatePercentage(); // 0x06000113
    private System.Void CallBack(System.String callbackType); // 0x06000114
    private System.Void Dispose(); // 0x06000115
    private System.Void ConflictCheck(); // 0x06000116
    private System.Void EnableKinematic(); // 0x06000117
    private System.Void DisableKinematic(); // 0x06000118
    private System.Void ResumeDelay(); // 0x06000119
    private System.Single linear(System.Single start, System.Single end, System.Single value); // 0x0600011A
    private System.Single clerp(System.Single start, System.Single end, System.Single value); // 0x0600011B
    private System.Single spring(System.Single start, System.Single end, System.Single value); // 0x0600011C
    private System.Single easeInQuad(System.Single start, System.Single end, System.Single value); // 0x0600011D
    private System.Single easeOutQuad(System.Single start, System.Single end, System.Single value); // 0x0600011E
    private System.Single easeInOutQuad(System.Single start, System.Single end, System.Single value); // 0x0600011F
    private System.Single easeInCubic(System.Single start, System.Single end, System.Single value); // 0x06000120
    private System.Single easeOutCubic(System.Single start, System.Single end, System.Single value); // 0x06000121
    private System.Single easeInOutCubic(System.Single start, System.Single end, System.Single value); // 0x06000122
    private System.Single easeInQuart(System.Single start, System.Single end, System.Single value); // 0x06000123
    private System.Single easeOutQuart(System.Single start, System.Single end, System.Single value); // 0x06000124
    private System.Single easeInOutQuart(System.Single start, System.Single end, System.Single value); // 0x06000125
    private System.Single easeInQuint(System.Single start, System.Single end, System.Single value); // 0x06000126
    private System.Single easeOutQuint(System.Single start, System.Single end, System.Single value); // 0x06000127
    private System.Single easeInOutQuint(System.Single start, System.Single end, System.Single value); // 0x06000128
    private System.Single easeInSine(System.Single start, System.Single end, System.Single value); // 0x06000129
    private System.Single easeOutSine(System.Single start, System.Single end, System.Single value); // 0x0600012A
    private System.Single easeInOutSine(System.Single start, System.Single end, System.Single value); // 0x0600012B
    private System.Single easeInExpo(System.Single start, System.Single end, System.Single value); // 0x0600012C
    private System.Single easeOutExpo(System.Single start, System.Single end, System.Single value); // 0x0600012D
    private System.Single easeInOutExpo(System.Single start, System.Single end, System.Single value); // 0x0600012E
    private System.Single easeInCirc(System.Single start, System.Single end, System.Single value); // 0x0600012F
    private System.Single easeOutCirc(System.Single start, System.Single end, System.Single value); // 0x06000130
    private System.Single easeInOutCirc(System.Single start, System.Single end, System.Single value); // 0x06000131
    private System.Single easeInBounce(System.Single start, System.Single end, System.Single value); // 0x06000132
    private System.Single easeOutBounce(System.Single start, System.Single end, System.Single value); // 0x06000133
    private System.Single easeInOutBounce(System.Single start, System.Single end, System.Single value); // 0x06000134
    private System.Single easeInBack(System.Single start, System.Single end, System.Single value); // 0x06000135
    private System.Single easeOutBack(System.Single start, System.Single end, System.Single value); // 0x06000136
    private System.Single easeInOutBack(System.Single start, System.Single end, System.Single value); // 0x06000137
    private System.Single punch(System.Single amplitude, System.Single value); // 0x06000138
    private System.Single easeInElastic(System.Single start, System.Single end, System.Single value); // 0x06000139
    private System.Single easeOutElastic(System.Single start, System.Single end, System.Single value); // 0x0600013A
    private System.Single easeInOutElastic(System.Single start, System.Single end, System.Single value); // 0x0600013B
    private static System.Void .cctor(); // 0x0600013C

    // Token: 0x02000007 | TypeDefIndex: 13632
    private sealed class EasingFunction : System.MulticastDelegate
    {
        public System.Void .ctor(System.Object object, System.IntPtr method); // 0x0600013D
        public virtual System.Single Invoke(System.Single start, System.Single end, System.Single Value); // 0x0600013E
        public virtual System.IAsyncResult BeginInvoke(System.Single start, System.Single end, System.Single Value, System.AsyncCallback callback, System.Object object); // 0x0600013F
        public virtual System.Single EndInvoke(System.IAsyncResult result); // 0x06000140
    }

    // Token: 0x02000008 | TypeDefIndex: 13633
    private sealed class ApplyTween : System.MulticastDelegate
    {
        public System.Void .ctor(System.Object object, System.IntPtr method); // 0x06000141
        public virtual System.Void Invoke(); // 0x06000142
        public virtual System.IAsyncResult BeginInvoke(System.AsyncCallback callback, System.Object object); // 0x06000143
        public virtual System.Void EndInvoke(System.IAsyncResult result); // 0x06000144
    }

    // Token: 0x02000009 | TypeDefIndex: 13634
    public enum EaseType
    {
        Type#38121 value__; // 0x0400004C
        Type#59350 easeInQuad; // 0x0400004D
        Type#59350 easeOutQuad; // 0x0400004E
        Type#59350 easeInOutQuad; // 0x0400004F
        Type#59350 easeInCubic; // 0x04000050
        Type#59350 easeOutCubic; // 0x04000051
        Type#59350 easeInOutCubic; // 0x04000052
        Type#59350 easeInQuart; // 0x04000053
        Type#59350 easeOutQuart; // 0x04000054
        Type#59350 easeInOutQuart; // 0x04000055
        Type#59350 easeInQuint; // 0x04000056
        Type#59350 easeOutQuint; // 0x04000057
        Type#59350 easeInOutQuint; // 0x04000058
        Type#59350 easeInSine; // 0x04000059
        Type#59350 easeOutSine; // 0x0400005A
        Type#59350 easeInOutSine; // 0x0400005B
        Type#59350 easeInExpo; // 0x0400005C
        Type#59350 easeOutExpo; // 0x0400005D
        Type#59350 easeInOutExpo; // 0x0400005E
        Type#59350 easeInCirc; // 0x0400005F
        Type#59350 easeOutCirc; // 0x04000060
        Type#59350 easeInOutCirc; // 0x04000061
        Type#59350 linear; // 0x04000062
        Type#59350 spring; // 0x04000063
        Type#59350 easeInBounce; // 0x04000064
        Type#59350 easeOutBounce; // 0x04000065
        Type#59350 easeInOutBounce; // 0x04000066
        Type#59350 easeInBack; // 0x04000067
        Type#59350 easeOutBack; // 0x04000068
        Type#59350 easeInOutBack; // 0x04000069
        Type#59350 easeInElastic; // 0x0400006A
        Type#59350 easeOutElastic; // 0x0400006B
        Type#59350 easeInOutElastic; // 0x0400006C
        Type#59350 punch; // 0x0400006D
    }

    // Token: 0x0200000A | TypeDefIndex: 13635
    public enum LoopType
    {
        Type#38121 value__; // 0x0400006E
        Type#59356 none; // 0x0400006F
        Type#59356 loop; // 0x04000070
        Type#59356 pingPong; // 0x04000071
    }

    // Token: 0x0200000B | TypeDefIndex: 13636
    public enum NamedValueColor
    {
        Type#38121 value__; // 0x04000072
        Type#59360 _Color; // 0x04000073
        Type#59360 _SpecColor; // 0x04000074
        Type#59360 _Emission; // 0x04000075
        Type#59360 _ReflectColor; // 0x04000076
    }

    // Token: 0x0200000C | TypeDefIndex: 13637
    public static class Defaults
    {
        Type#44813 time; // 0x04000077
        Type#44813 delay; // 0x04000078
        Type#59359 namedColorValue; // 0x04000079
        Type#59355 loopType; // 0x0400007A
        Type#59349 easeType; // 0x0400007B
        Type#44813 lookSpeed; // 0x0400007C
        Type#28956 isLocal; // 0x0400007D
        Type#45185 space; // 0x0400007E
        Type#28956 orientToPath; // 0x0400007F
        Type#30105 color; // 0x04000080
        Type#44813 updateTimePercentage; // 0x04000081
        Type#44813 updateTime; // 0x04000082
        Type#44813 lookAhead; // 0x04000083
        Type#28956 useRealTime; // 0x04000084
        Type#49111 up; // 0x04000085
        private static System.Void .cctor(); // 0x06000145
    }

    // Token: 0x0200000D | TypeDefIndex: 13638
    private class CRSpline
    {
        Type#26854 pts; // 0x04000086
        public System.Void .ctor(Type#26850 pts); // 0x06000146
        public UnityEngine.Vector3 Interp(System.Single t); // 0x06000147
    }

    // Token: 0x0200000E | TypeDefIndex: 13639
    private sealed class <Start>d__229 : Type#12861, System.Collections.IEnumerator, System.IDisposable
    {
        Type#38101 <>1__state; // 0x04000087
        Type#41085 <>2__current; // 0x04000088
        Type#50494 <>4__this; // 0x04000089
        System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000001
        System.Object System.Collections.IEnumerator.Current { get; } // 0x17000002
        public System.Void .ctor(System.Int32 <>1__state); // 0x06000148
        private virtual System.Void System.IDisposable.Dispose(); // 0x06000149
        private virtual System.Boolean MoveNext(); // 0x0600014A
        private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x0600014B
        private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x0600014C
        private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x0600014D
    }

    // Token: 0x0200000F | TypeDefIndex: 13640
    private sealed class <TweenDelay>d__145 : Type#12861, System.Collections.IEnumerator, System.IDisposable
    {
        Type#38101 <>1__state; // 0x0400008A
        Type#41085 <>2__current; // 0x0400008B
        Type#50494 <>4__this; // 0x0400008C
        System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000003
        System.Object System.Collections.IEnumerator.Current { get; } // 0x17000004
        public System.Void .ctor(System.Int32 <>1__state); // 0x0600014E
        private virtual System.Void System.IDisposable.Dispose(); // 0x0600014F
        private virtual System.Boolean MoveNext(); // 0x06000150
        private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06000151
        private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000152
        private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000153
    }

    // Token: 0x02000010 | TypeDefIndex: 13641
    private sealed class <TweenRestart>d__147 : Type#12861, System.Collections.IEnumerator, System.IDisposable
    {
        Type#38101 <>1__state; // 0x0400008D
        Type#41085 <>2__current; // 0x0400008E
        Type#50494 <>4__this; // 0x0400008F
        System.Object System.Collections.Generic.IEnumerator<System.Object>.Current { get; } // 0x17000005
        System.Object System.Collections.IEnumerator.Current { get; } // 0x17000006
        public System.Void .ctor(System.Int32 <>1__state); // 0x06000154
        private virtual System.Void System.IDisposable.Dispose(); // 0x06000155
        private virtual System.Boolean MoveNext(); // 0x06000156
        private virtual System.Object System.Collections.Generic.IEnumerator<System.Object>.get_Current(); // 0x06000157
        private virtual System.Void System.Collections.IEnumerator.Reset(); // 0x06000158
        private virtual System.Object System.Collections.IEnumerator.get_Current(); // 0x06000159
    }
}

// Token: 0x02000011 | TypeDefIndex: 13644
internal class UnitySourceGeneratedAssemblyMonoScriptTypes_v1
{
    private static MonoScriptData Get(); // 0x0600015A
    public System.Void .ctor(); // 0x0600015B

    // Token: 0x02000012 | TypeDefIndex: 13643
    private struct MonoScriptData
    {
        Type#25970 FilePathsData; // 0x04000090
        Type#25970 TypesData; // 0x04000091
        Type#38105 TotalTypes; // 0x04000092
        Type#38105 TotalFiles; // 0x04000093
        Type#28953 IsEditorOnly; // 0x04000094
    }
}

// Token: 0x020003B1 | TypeDefIndex: 14573
internal sealed class <PrivateImplementationDetails>
{
    Type#50571 D80B67A1D02902AE5D7191307292C3C67C649921F171E2134167024364335999; // 0x04000AE2
    Type#50573 DFCB7CFFBE74CD916E10A746180A2BE76EF4C4565F8C86D7A7D304C16DF9B3AB; // 0x04000AE3
    internal static System.UInt32 ComputeStringHash(System.String s); // 0x06001383

    // Token: 0x020003B2 | TypeDefIndex: 14571
    private struct __StaticArrayInitTypeSize=18325
    {
    }

    // Token: 0x020003B3 | TypeDefIndex: 14572
    private struct __StaticArrayInitTypeSize=28483
    {
    }
}
