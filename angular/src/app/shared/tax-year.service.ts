import { Injectable } from '@angular/core';

/** The tax year that the screens show. It is kept while moving from one screen to another. */
@Injectable({ providedIn: 'root' })
export class TaxYearService {
  private chosen: number | null = null;

  /** The chosen year; until then, the current one or, without rules for it, the last one that has them. */
  pick(years: number[]): number {
    const year = this.chosen ?? new Date().getFullYear();
    return years.includes(year) ? year : Math.max(...years);
  }

  choose(year: number): void {
    this.chosen = year;
  }
}
