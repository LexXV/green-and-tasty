import { DatePipe } from '@angular/common';
import { Component, inject, input, OnChanges } from '@angular/core';
import { ReadState, ReadStatus } from '../../shared/read-state';
import { Catalog, ReviewPage } from './catalog';

@Component({
  selector: 'app-reviews',
  imports: [DatePipe, ReadStatus],
  templateUrl: './reviews.html',
  styleUrls: ['./discovery.scss', './reviews.scss'],
})
export class Reviews implements OnChanges {
  private readonly catalog = inject(Catalog);
  readonly locationId = input.required<string>();
  protected readonly reviews = new ReadState<ReviewPage>();
  protected type = 'Service';
  protected sort = 'NewestFirst';

  ngOnChanges() {
    this.load(1);
  }

  protected load(page: number, type = this.type, sort = this.sort) {
    this.type = type;
    this.sort = sort;
    this.reviews.load(this.catalog.reviews(this.locationId(), type, sort, page));
  }
}
