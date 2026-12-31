class_name AwakenState
extends ActorState

func enter_state():
	state_actor.stateLabel.text = "awaken"

	if state_actor.anim.has_animation("awaken"):
		state_actor.anim.connect("animation_finished", on_animation_finished)
		state_actor.anim.play("awaken")	

	else:
		state_actor.awaken()

func exit_state():
	if state_actor.anim.has_animation("awaken"):
		state_actor.anim.disconnect("animation_finished", on_animation_finished)

func on_animation_finished(_animation_name: String) -> void:
	
	if _animation_name !=  "awaken": return

	if state_actor is BaseEnemy:
		state_actor.selected_state = state_actor.default_state_on_awake
		state_actor.awaken()

	else:
		state_actor.selected_state = BaseActor.STATES.IDLE

