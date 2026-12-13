set -e
for n in Mum Dad; do blender -b --python-exit-code 1 -P model.py -- $n > /tmp/$n.log 2>&1 || { tail -18 /tmp/$n.log;exit 1; };done
ls -lh *glb
