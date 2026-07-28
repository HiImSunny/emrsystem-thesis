import numpy as np
from typing import List, Tuple, Dict, Any


def expected_calibration_error(
    confidences: List[float],
    correct: List[bool],
    n_bins: int = 10,
) -> float:
    """
    Compute the Expected Calibration Error (ECE).
    """
    conf = np.array(confidences)
    acc = np.array(correct, dtype=float)
    if len(conf) == 0:
        return 0.0
    
    bin_edges = np.linspace(0.0, 1.0, n_bins + 1)
    ece = 0.0
    n = len(conf)
    
    for i in range(n_bins):
        # Handle the last bin inclusive or not
        if i == n_bins - 1:
            mask = (conf >= bin_edges[i]) & (conf <= bin_edges[i + 1])
        else:
            mask = (conf >= bin_edges[i]) & (conf < bin_edges[i + 1])
            
        bin_size = mask.sum()
        if bin_size == 0:
            continue
            
        bin_conf = conf[mask].mean()
        bin_acc = acc[mask].mean()
        ece += (bin_size / n) * abs(bin_acc - bin_conf)
        
    return float(ece)


def reliability_diagram_data(
    confidences: List[float],
    correct: List[bool],
    n_bins: int = 10,
) -> List[Dict[str, Any]]:
    """
    Compute reliability diagram bins.
    """
    conf = np.array(confidences)
    acc = np.array(correct, dtype=float)
    bin_edges = np.linspace(0.0, 1.0, n_bins + 1)
    bins = []
    
    for i in range(n_bins):
        if i == n_bins - 1:
            mask = (conf >= bin_edges[i]) & (conf <= bin_edges[i + 1])
        else:
            mask = (conf >= bin_edges[i]) & (conf < bin_edges[i + 1])
            
        bin_size = mask.sum()
        if bin_size == 0:
            bins.append({
                "confidence": float((bin_edges[i] + bin_edges[i + 1]) / 2),
                "accuracy": 0.0,
                "count": 0
            })
        else:
            bins.append({
                "confidence": float(conf[mask].mean()),
                "accuracy": float(acc[mask].mean()),
                "count": int(bin_size)
            })
    return bins
