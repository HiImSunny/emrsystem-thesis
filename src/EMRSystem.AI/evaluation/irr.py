from typing import List
import numpy as np


def cohen_kappa(rater1: List[int], rater2: List[int]) -> float:
    """
    Compute Cohen's Kappa for two raters.
    """
    if len(rater1) != len(rater2) or len(rater1) == 0:
        return 0.0
        
    labels = sorted(set(rater1) | set(rater2))
    n = len(rater1)
    label_to_idx = {l: i for i, l in enumerate(labels)}
    k = len(labels)
    
    conf = np.zeros((k, k), dtype=float)
    for a, b in zip(rater1, rater2):
        conf[label_to_idx[a], label_to_idx[b]] += 1
        
    po = np.trace(conf) / n
    row_sums = conf.sum(axis=1) / n
    col_sums = conf.sum(axis=0) / n
    pe = float(np.dot(row_sums, col_sums))
    
    if pe == 1.0:
        return 1.0
    return (po - pe) / (1.0 - pe)


def fleiss_kappa(ratings_matrix: List[List[int]], n_categories: int) -> float:
    """
    Compute Fleiss' Kappa for multiple raters.
    ratings_matrix shape: [N_subjects, N_categories], where each cell is the count of raters choosing category j.
    """
    matrix = np.array(ratings_matrix, dtype=float)
    N, k = matrix.shape
    n = matrix[0].sum()  # number of raters
    
    p_j = matrix.sum(axis=0) / (N * n)
    P_i = ((matrix ** 2).sum(axis=1) - n) / (n * (n - 1))
    P_bar = P_i.mean()
    P_e_bar = (p_j ** 2).sum()
    
    if P_e_bar == 1.0:
        return 1.0
    return (P_bar - P_e_bar) / (1.0 - P_e_bar)
