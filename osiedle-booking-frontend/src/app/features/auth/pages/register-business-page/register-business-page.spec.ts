import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RegisterBusinessPage } from './register-business-page';

describe('RegisterBusinessPage', () => {
  let component: RegisterBusinessPage;
  let fixture: ComponentFixture<RegisterBusinessPage>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RegisterBusinessPage],
    }).compileComponents();

    fixture = TestBed.createComponent(RegisterBusinessPage);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
