"""Reassemble the original Blender export and video with Python 3."""
from pathlib import Path
import gzip
import hashlib

root = Path(__file__).resolve().parent

def restore(name, data, expected):
    target = root / name
    if hashlib.sha256(data).hexdigest() != expected:
        raise ValueError(f'Checksum failed for {name}')
    if target.exists():
        if target.read_bytes() != data:
            raise FileExistsError(f'Keep or rename your edited {name} first')
    else:
        with target.open('xb') as f:
            f.write(data)
    print(f'Verified {name}')

restore('Tehran.glb', gzip.decompress((root / 'Tehran.glb.gz').read_bytes()), '7f4cdd10e9af6d1f46278511e7e7b2ae019089d0c3014a9b6ac285a30f8f0d5b')
restore('Tehran-Run.mp4', b''.join((root / f'Tehran-Run.mp4.{i:02}').read_bytes()
                                  for i in range(2)), '0306a6a5e2b14e8b9928339945065f17f7a3d1f60d705047d8073e4e2de2b4e6')
