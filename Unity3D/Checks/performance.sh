#!/usr/bin/env bash
# Read-only sampling during manual play. Do not copy arbitrary logs off the phone.
set -euo pipefail
: "${ANDROID_SERIAL:?select an authorized test device}"
app=ir.flyingslipper.urp.playtest
seconds=${1:-1200}
[[ $seconds =~ ^[1-9][0-9]*$ ]]
pid=$(adb shell pidof "$app" | tr -d '\r')
[[ $pid =~ ^[0-9]+$ ]]
since=$(adb shell date '+%m-%d\ %H:%M:%S.000' | tr -d '\r')
start=$SECONDS
while true; do
    [[ $(adb shell pidof "$app" | tr -d '\r') == "$pid" ]] || { echo "Process exited or restarted"; exit 1; }
    echo "Elapsed $((SECONDS-start)) seconds"
    adb shell dumpsys meminfo "$app" | grep -E 'TOTAL|Native Heap'
    adb shell dumpsys battery | grep -E 'powered:|level:|temperature:'
    remaining=$((seconds-SECONDS+start))
    (( remaining>0 )) || break
    sleep "$((remaining<60?remaining:60))"
done
adb logcat -d --pid="$pid" -T "$since" -s Unity:I | awk '
/ChaseFrames target=/ {
    print
    for(i=1;i<=NF;i++){
        split($i,a,"=")
        if(a[1]=="target") hz=a[2]
        if(a[1]=="frames") frames[hz]+=a[2]
        if(a[1]=="ms") ms[hz]+=a[2]
    }
}
END{
    if(!hz){print "No windows. Enable local statistics and play continuously.";exit 1}
    for(h in frames)printf "Target %s, sampled %.1fs, mean %.2f fps\n",h,ms[h]/1000,frames[h]*1000/ms[h]
}'
