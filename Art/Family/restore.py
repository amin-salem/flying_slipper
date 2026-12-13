"""Extract and verify the full-detail slipper model."""
import gzip
import hashlib
from pathlib import Path
path = Path(__file__).with_name('Slipper.glb')
data = gzip.decompress(path.with_suffix('.glb.gz').read_bytes())
if hashlib.sha256(data).hexdigest() != 'ce9eab9df2046e7234ce0044258557f8624405da2cb7f9bbc5dd0fda95f9aeed':
    raise ValueError('Slipper archive checksum failed')
if not path.exists():
    with path.open('xb') as f:
        f.write(data)
elif data != path.read_bytes():
    raise FileExistsError('Keep or rename your edited Slipper.glb first')
print('Verified Slipper.glb')
