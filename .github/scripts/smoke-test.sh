#!/usr/bin/env bash
set -euo pipefail

PAQUETE=com.archi.vs.roguelikemvp

mkdir -p smoke

adb install -r build/Android/Android.apk
adb logcat -c
adb shell monkey -p $PAQUETE -c android.intent.category.LAUNCHER 1

sleep 30

adb exec-out screencap -p > smoke/captura.png
adb logcat -d > smoke/logcat.txt
adb shell pidof $PAQUETE