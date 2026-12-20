namespace Flexy.GameFlow;

public record struct LibCtx ( FlowNode Src )
{
	public Service_GameFlow	FlowService		=> Src.Graph.Flow;

	public State.Opener		GetState<T>		( String? guid = null )	where T: State				=> FlowService.GetOpener_ByStateType<T>( Src, guid );
	public T				GetOpener<T>	( String? guid = null )	where T: struct, IOpener	=> FlowService.GetOpener_ByOpenerType<T>( Src, guid );
	
	public static LibCtx	FromWidget		( MonoBehaviour w ) => w;
	public static implicit operator  LibCtx ( Component src )	=> new ( (src as State ?? src.GetComponentInParent<State>())?.Node ?? src.GetService<GameStage>().Node );
}